using System.Net;
using System.Net.Http.Json;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using WebStore.Model.DataModels;
using WebStore.Services.Interfaces;
using WebStore.Tests.Infrastructure;
using WebStore.Web.Configuration;

namespace WebStore.Tests.IntegrationTests;

[Trait("Category", "SqlServer")]
public sealed class ApiConfigurationTests
{
    [Fact]
    public async Task Swagger_describes_all_operations_and_bearer_but_login_is_anonymous()
    {
        await using var host = new ApiTestHost(); host.Start();
        var document = (await host.Client.GetFromJsonAsync<JsonObject>("/swagger/v1/swagger.json"))!;
        Assert.Equal("WebStore API", document["info"]!["title"]!.GetValue<string>());
        var paths = document["paths"]!.AsObject();
        var schemas = document["components"]!["schemas"]!;
        Assert.Null(schemas["JwtOptionsVm"]);
        Assert.Contains(schemas["ProductWriteRequest"]!["required"]!.AsArray(), x => x!.GetValue<string>() == "imageBytes");
        Assert.DoesNotContain(schemas["ProductUpdateRequest"]!["required"]!.AsArray(), x => x!.GetValue<string>() == "imageBytes");
        Assert.NotNull(schemas["ProductUpdateRequest"]!["properties"]!["imageBytes"]);
        Assert.Equal(26, paths.Count);
        Assert.Null(paths["/api/catalog"]!["get"]!["security"]);
        Assert.Null(paths["/api/AccountApi/Register"]!["post"]!["security"]);
        Assert.NotNull(paths["/api/shop/orders"]!["post"]!["security"]![0]!["Bearer"]);
        Assert.NotNull(paths["/api/shop/orders/checkout/{key}"]!["get"]!["security"]![0]!["Bearer"]);
        Assert.NotNull(paths["/api/OrderApi/{id}/status"]!["put"]!["responses"]!["403"]);
        var chat = paths["/api/chat/recipients"]!["get"]!;
        Assert.NotNull(chat["security"]![0]!["Bearer"]);
        Assert.NotNull(chat["responses"]!["401"]);
        Assert.Null(chat["responses"]!["403"]);
        foreach (var resource in new[] { "Product", "Order", "Invoice", "Store", "Address" })
        {
            var path = "/api/" + resource + "Api";
            foreach (var method in new[] { "get", "post", "put" })
            {
                var operation = paths[path]![method]!;
                Assert.NotNull(operation["security"]![0]!["Bearer"]);
                Assert.NotNull(operation["responses"]!["401"]);
                Assert.NotNull(operation["responses"]!["403"]);
                Assert.NotNull(operation["responses"]!["400"]!["content"]!["application/problem+json"]);
            }
            Assert.NotNull(paths[path + "/{id}"]!["get"]);
            var deletion = paths[path + "/{id}"]!["delete"]!;
            Assert.NotNull(deletion["security"]![0]!["Bearer"]);
            Assert.NotNull(deletion["responses"]!["204"]);
            Assert.NotNull(deletion["responses"]!["409"]);
        }
        Assert.NotNull(paths["/api/LookupsApi"]!["get"]!["security"]![0]!["Bearer"]);
        Assert.NotNull(paths["/api/StoreApi/{storeId}/employees/{employeeId}"]!["put"]);
        Assert.NotNull(paths["/api/AddressApi/customer/{customerId}/defaults"]!["put"]);
        var login = paths["/api/AccountApi/Login"]!["post"]!;
        Assert.Null(login["security"]);
        Assert.NotNull(login["requestBody"]!["content"]!["multipart/form-data"]);
        Assert.Equal("bearer", document["components"]!["securitySchemes"]!["Bearer"]!["scheme"]!.GetValue<string>());
        var schema = document["components"]!["schemas"]!["LoginUserVm"];
        if (schema is not null) Assert.Contains(schema["required"]!.AsArray(), x => x!.GetValue<string>() == "login");
        using var ui = await host.Client.GetAsync("/swagger/index.html");
        Assert.Equal(HttpStatusCode.OK, ui.StatusCode);
        Assert.Contains("swagger-ui", await ui.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.NotFound, (await host.Client.GetAsync("/api/does-not-exist")).StatusCode);
        using var root = await host.Client.GetAsync("/");
        Assert.Equal(HttpStatusCode.OK, root.StatusCode);
        Assert.Contains("<div id=\"root\">", await root.Content.ReadAsStringAsync());
        using var http = host.Factory.CreateClient(new() { BaseAddress = new Uri("http://localhost:5080"), AllowAutoRedirect = false });
        using var redirect = await http.GetAsync("/api/ProductApi");
        Assert.Equal(HttpStatusCode.TemporaryRedirect, redirect.StatusCode);
        Assert.Equal("https://localhost:7080/api/ProductApi", redirect.Headers.Location!.ToString());
    }

    [Fact]
    public async Task Swagger_distinguishes_create_and_update_ids_for_all_five_resources()
    {
        await using var host = new ApiTestHost();
        host.Start();
        var document = (await host.Client.GetFromJsonAsync<JsonObject>("/swagger/v1/swagger.json"))!;
        var paths = document["paths"]!.AsObject();
        foreach (var resource in new[] { "Product", "Order", "Invoice", "Store", "Address" })
        {
            var operations = paths[$"/api/{resource}Api"]!;
            foreach (var method in new[] { "post", "put" })
            {
                var updating = method == "put";
                var operation = operations[method]!;
                Assert.Contains(updating ? "dodatnie" : "pominąć", operation["description"]?.GetValue<string>() ?? "");
                var content = operation["requestBody"]!["content"]!.AsObject();
                Assert.True(content.ContainsKey("application/json"));
                foreach (var mediaType in content)
                {
                    var parts = Assert.IsType<JsonArray>(mediaType.Value!["schema"]!["allOf"]);
                    var reference = parts[0]!["$ref"]!.GetValue<string>().Split('/')[^1];
                    var model = document["components"]!["schemas"]![reference]!;
                    Assert.DoesNotContain("id", RequiredProperties(model));
                    if (resource == "Product")
                        foreach (var field in new[] { "price", "weight", "categoryId", "supplierId" })
                            Assert.Contains(field, RequiredProperties(model));

                    var rule = parts[1]!;
                    Assert.Equal(updating, RequiredProperties(rule).Contains("id"));
                    var id = rule["properties"]!["id"]!;
                    Assert.Equal("integer", id["type"]!.GetValue<string>());
                    Assert.Equal(updating ? 1 : 0, id["minimum"]!.GetValue<int>());
                    Assert.Equal(!updating, id["nullable"]?.GetValue<bool>() ?? false);
                    if (!updating) Assert.Equal(0, id["maximum"]!.GetValue<int>());
                }
            }
        }

        var defaults = paths["/api/AddressApi/customer/{customerId}/defaults"]!["put"]!;
        Assert.Null(defaults["requestBody"]!["content"]!["application/json"]!["schema"]!["allOf"]);

        static IEnumerable<string> RequiredProperties(JsonNode schema)
            => schema["required"]?.AsArray().Select(x => x!.GetValue<string>()) ?? [];
    }

    [Fact]
    public async Task Swagger_is_unavailable_in_production_and_api_still_requires_authentication()
    {
        await using var host = new ApiTestHost("Production"); host.Start();
        foreach (var url in new[] { "/swagger", "/swagger/index.html", "/swagger/v1/swagger.json" })
            Assert.Equal(HttpStatusCode.NotFound, (await host.Client.GetAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await host.Client.GetAsync("/api/ProductApi")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await host.Client.GetAsync("/")).StatusCode);
    }

    [Fact]
    public async Task Unexpected_service_failures_return_generic_500_for_each_resource()
    {
        await using var host = new ApiTestHost(configure: services =>
        {
            services.Replace(ServiceDescriptor.Scoped(_ => DispatchProxy.Create<IProductService, FailingService>()));
            services.Replace(ServiceDescriptor.Scoped(_ => DispatchProxy.Create<IOrderService, FailingService>()));
            services.Replace(ServiceDescriptor.Scoped(_ => DispatchProxy.Create<IInvoiceService, FailingService>()));
            services.Replace(ServiceDescriptor.Scoped(_ => DispatchProxy.Create<IStoreService, FailingService>()));
            services.Replace(ServiceDescriptor.Scoped(_ => DispatchProxy.Create<IAddressService, FailingService>()));
        });
        host.Start(); await host.SeedAccountsAsync(); await host.AuthorizeAsync();
        foreach (var resource in new[] { "Product", "Order", "Invoice", "Store", "Address" })
        {
            using var response = await host.Client.GetAsync("/api/" + resource + "Api");
            await BusinessApiTests.Problem(response, 500);
            var body = await response.Content.ReadAsStringAsync();
            Assert.DoesNotContain("diagnostyka-wewnetrzna", body);
            Assert.DoesNotContain("IOException", body);
        }
        Assert.Contains(host.Logs.Messages, x => x.Contains("Nieoczekiwana awaria"));
    }

    [Theory]
    [InlineData("JwtOptions:SecretKey", "")]
    [InlineData("JwtOptions:SecretKey", "short")]
    [InlineData("JwtOptions:Issuer", "")]
    [InlineData("JwtOptions:Audience", "")]
    [InlineData("JwtOptions:TokenExpirationMinutes", "0")]
    public async Task Invalid_jwt_configuration_fails_before_serving_requests(string key, string value)
    {
        await using var host = new ApiTestHost(settings: new() { [key] = value });
        var exception = Assert.ThrowsAny<Exception>(() => host.Start());
        Assert.Contains("JwtOptions", exception.ToString(), StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(host.Key, exception.ToString());
        Assert.Equal(5, host.Data.InNewContext(db => db.Users.Count()));
    }

    [Fact]
    public async Task Disabled_bootstrap_does_not_create_accounts_or_roles()
    {
        await using var host = new ApiTestHost(); host.Start();
        Assert.Equal(5, host.Data.InNewContext(db => db.Users.Count()));
        Assert.Equal(0, host.Data.InNewContext(db => db.Roles.Count()));
    }

    [Fact]
    public async Task Bootstrap_is_repeatable_and_does_not_reset_password()
    {
        var password = NewPassword();
        await using var host = new ApiTestHost(settings: BootstrapSettings(password)); host.Start();
        Assert.Equal(6, host.Data.InNewContext(db => db.Users.Count()));
        await using var scope = host.Factory.Services.CreateAsyncScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        var user = (await users.FindByEmailAsync("bootstrap@example.test"))!;
        Assert.IsType<User>(user); Assert.True(await users.IsInRoleAsync(user, "Admin"));
        Assert.Equal(host.Clock.Now.UtcDateTime, user.RegistrationDate);
        var hash = user.PasswordHash;
        var otherPassword = NewPassword();
        host.Factory.Services.GetRequiredService<IConfiguration>()["Bootstrap:Password"] = otherPassword;
        await scope.ServiceProvider.GetRequiredService<BootstrapAccount>().RunAsync();
        Assert.Equal(hash, host.Data.InNewContext(db => db.Users.Single(x => x.Id == user.Id).PasswordHash));
        Assert.True(await users.CheckPasswordAsync(user, password));
        Assert.False(await users.CheckPasswordAsync(user, otherPassword));
        Assert.Equal(6, host.Data.InNewContext(db => db.Users.Count()));
        using var response = await host.LoginAsync("bootstrap@example.test", password);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.DoesNotContain(host.Logs.Messages, x => x.Contains(password) || x.Contains(otherPassword));
    }

    [Fact]
    public async Task Bootstrap_collision_does_not_promote_existing_user()
    {
        await using var host = new ApiTestHost(settings: BootstrapSettings(NewPassword()));
        host.Data.Db.Users.Add(new User
        {
            UserName = "existing-user", NormalizedUserName = "EXISTING-USER", Email = "bootstrap@example.test",
            NormalizedEmail = "BOOTSTRAP@EXAMPLE.TEST", FirstName = "Existing", LastName = "User", RegistrationDate = TestEnvironment.Now
        });
        host.Data.Db.SaveChanges();
        var exception = Assert.ThrowsAny<Exception>(() => host.Start());
        Assert.Contains("Kolizja konta", exception.ToString());
        Assert.Equal(6, host.Data.InNewContext(db => db.Users.Count()));
        Assert.Equal(0, host.Data.InNewContext(db => db.UserRoles.Count()));
        Assert.Equal(0, host.Data.InNewContext(db => db.Roles.Count()));
    }

    [Fact]
    public async Task Production_bootstrap_and_incomplete_settings_are_rejected_without_changes()
    {
        await using (var host = new ApiTestHost("Production", BootstrapSettings(NewPassword())))
        {
            Assert.Contains("Development", Assert.ThrowsAny<Exception>(() => host.Start()).ToString());
            Assert.Equal(5, host.Data.InNewContext(db => db.Users.Count()));
        }
        await using (var host = new ApiTestHost(settings: new() { ["Bootstrap:Enabled"] = "true" }))
        {
            Assert.Contains("Bootstrap", Assert.ThrowsAny<Exception>(() => host.Start()).ToString());
            Assert.Equal(0, host.Data.InNewContext(db => db.Roles.Count()));
        }
    }

    private static string NewPassword() => "Aa1!" + Convert.ToHexString(RandomNumberGenerator.GetBytes(16));
    private static Dictionary<string, string?> BootstrapSettings(string password) => new()
    {
        ["Bootstrap:Enabled"] = "true", ["Bootstrap:Email"] = "bootstrap@example.test", ["Bootstrap:Password"] = password,
        ["Bootstrap:FirstName"] = "Test", ["Bootstrap:LastName"] = "Bootstrap"
    };

    public class FailingService : DispatchProxy
    {
        protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
            => throw new IOException("diagnostyka-wewnetrzna");
    }
}
