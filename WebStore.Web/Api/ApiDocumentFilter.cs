using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace WebStore.Web.Api;

public sealed class ApiDocumentFilter : IDocumentFilter
{
    public void Apply(OpenApiDocument document, DocumentFilterContext context)
    {
        // Swashbuckle traktuje Required.DisallowNull jako wymóg obecności pola.
        if (document.Components?.Schemas is { } schemas &&
            schemas.TryGetValue(nameof(ProductUpdateRequest), out var productUpdate))
            productUpdate.Required?.Remove("imageBytes");

        foreach (var description in context.ApiDescriptions)
        {
            var path = "/" + description.RelativePath;
            if (!document.Paths.TryGetValue(path, out var item) || item.Operations is null) continue;
            var operation = item.Operations.First(x => string.Equals(x.Key.ToString(), description.HttpMethod, StringComparison.OrdinalIgnoreCase)).Value;
            DescribeWriteId(operation, description);
            // Filtr wyjątków i walidacja zwracają ProblemDetails, nie zwykłe application/json.
            if (operation.Responses is not null)
                foreach (var response in operation.Responses.Where(x => int.TryParse(x.Key, out var status) && status >= 400))
                    if (response.Value is OpenApiResponse concrete && concrete.Content?.Values.FirstOrDefault() is { } body)
                        concrete.Content = new Dictionary<string, OpenApiMediaType> { ["application/problem+json"] = body };
            if (description.ActionDescriptor.EndpointMetadata.OfType<IAllowAnonymous>().Any()) continue;
            operation.Security = [new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", document)] = []
            }];
            operation.Responses ??= new OpenApiResponses();
            operation.Responses.TryAdd("401", new OpenApiResponse { Description = "Brak poprawnego tokenu JWT." });
            if (description.ActionDescriptor.EndpointMetadata.OfType<IAuthorizeData>()
                .Any(authorization => authorization.Roles == "Admin"))
                operation.Responses.TryAdd("403", new OpenApiResponse { Description = "Wymagana rola Admin." });
        }
    }

    private static void DescribeWriteId(OpenApiOperation operation, ApiDescription description)
    {
        if (description.HttpMethod is not { } method || operation.RequestBody?.Content is not { } content)
            return;

        bool updating = HttpMethods.IsPut(method);
        if ((!updating && !HttpMethods.IsPost(method))
            || !description.ParameterDescriptions.Any(p => p.Source == BindingSource.Body
                && p.Type.GetProperty("Id")?.PropertyType == typeof(int?)))
            return;

        operation.Description = updating
            ? "Aktualizuje istniejący rekord. Pole id w treści żądania musi być dodatnie."
            : "Tworzy rekord. Pole id można pominąć, ustawić na null lub na 0.";
        var idRule = new OpenApiSchema
        {
            Type = JsonSchemaType.Object,
            Required = updating ? new HashSet<string> { "id" } : null,
            Properties = new Dictionary<string, IOpenApiSchema>
            {
                ["id"] = new OpenApiSchema
                {
                    Type = updating ? JsonSchemaType.Integer : JsonSchemaType.Integer | JsonSchemaType.Null,
                    Format = "int32",
                    Minimum = updating ? "1" : "0",
                    Maximum = updating ? null : "0",
                    Example = JsonValue.Create(updating ? 1 : 0)
                }
            }
        };

        // Ograniczenie dotyczy konkretnej metody i nie zmienia wspólnego schematu.
        foreach (var mediaType in content.Values)
            if (mediaType.Schema is { } model)
                mediaType.Schema = new OpenApiSchema { AllOf = [model, idRule] };
    }
}
