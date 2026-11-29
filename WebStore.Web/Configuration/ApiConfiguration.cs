using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Newtonsoft.Json;
using WebStore.Services.ConcreteServices;
using WebStore.Services.Interfaces;
using WebStore.ViewModels.VM;
using WebStore.Web.Api;
using WebStore.Web.Chat;

namespace WebStore.Web.Configuration;

public static class ApiConfiguration
{
    public static IServiceCollection AddWebStoreApi(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<JwtOptionsVm>().Bind(configuration.GetSection("JwtOptions"))
            .Validate(x => !string.IsNullOrWhiteSpace(x.Issuer) && !string.IsNullOrWhiteSpace(x.Audience), "Uzupełnij JwtOptions:Issuer i Audience.")
            .Validate(x => !string.IsNullOrWhiteSpace(x.SecretKey) && Encoding.UTF8.GetByteCount(x.SecretKey) >= 32, "Ustaw JwtOptions__SecretKey: losowy klucz o długości co najmniej 32 bajtów UTF-8.")
            .Validate(x => x.TokenExpirationMinutes > 0, "JwtOptions:TokenExpirationMinutes musi być dodatni.")
            .ValidateOnStart();
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<BootstrapAccount>();
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptionsVm>, TimeProvider>((options, settings, clock) =>
            {
                var jwt = settings.Value;
                options.MapInboundClaims = false;
                options.IncludeErrorDetails = false;
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var request = context.Request;
                        // Przeglądarkowe WebSocket i EventSource nie ustawiają nagłówka Authorization.
                        if (request.Path == ChatHub.Path
                            && (context.HttpContext.WebSockets.IsWebSocketRequest || (HttpMethods.IsGet(request.Method)
                                && request.Headers.Accept.Any(value => value?.Contains("text/event-stream", StringComparison.OrdinalIgnoreCase) == true)))
                            && !request.Headers.ContainsKey("Authorization")
                            && request.Query.TryGetValue("access_token", out var token) && token.Count == 1)
                            context.Token = token[0];
                        return Task.CompletedTask;
                    },
                    OnTokenValidated = async context =>
                    {
                        if (!context.Request.Path.StartsWithSegments(ChatHub.Path)) return;
                        var audience = context.HttpContext.RequestServices.GetRequiredService<ChatAudience>();
                        var account = await audience.FindPersonAsync(ChatUserIdProvider.ReadId(context.Principal),
                            context.HttpContext.RequestAborted);
                        if (account is null) context.Fail("Konto czatu jest niedostępne.");
                    }
                };
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true, ValidIssuer = jwt.Issuer,
                    ValidateAudience = true, ValidAudience = jwt.Audience,
                    ValidateIssuerSigningKey = true, RequireSignedTokens = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SecretKey)),
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                    ValidateLifetime = true, RequireExpirationTime = true, ClockSkew = TimeSpan.Zero,
                    NameClaimType = "name", RoleClaimType = "role",
                    LifetimeValidator = (notBefore, expires, _, _) => expires.HasValue
                        && expires.Value > clock.GetUtcNow().UtcDateTime
                        && (!notBefore.HasValue || notBefore.Value <= clock.GetUtcNow().UtcDateTime)
                };
            });
        services.AddAuthorization();
        services.AddScoped<ChatAudience>();
        services.AddSingleton<IUserIdProvider, ChatUserIdProvider>();
        services.AddSignalR();
        services.AddControllers(options => options.Filters.Add<ApiExceptionFilter>())
            .AddNewtonsoftJson(options => options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore)
            .ConfigureApiBehaviorOptions(options => options.InvalidModelStateResponseFactory = context =>
            {
                // Komunikaty parsera potrafią zawierać przesłaną wartość, również hasło.
                var errors = context.ModelState.Where(x => x.Value?.Errors.Count > 0)
                    .ToDictionary(x => x.Key, _ => new[] { "Brak wymaganej wartości lub niepoprawny format pola." });
                return new BadRequestObjectResult(new ValidationProblemDetails(errors)
                {
                    Status = 400, Title = "Niepoprawne dane żądania.", Instance = context.HttpContext.Request.Path
                }) { ContentTypes = { "application/problem+json" } };
            });
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo { Title = "WebStore API", Version = "v1" });
            options.SupportNonNullableReferenceTypes();
            options.NonNullableReferenceTypesAsRequired();
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http, Scheme = "bearer", BearerFormat = "JWT",
                Description = "Wklej token uzyskany przez logowanie. Operacje biznesowe wymagają roli Admin."
            });
            options.DocumentFilter<ApiDocumentFilter>();
        });
        services.AddSwaggerGenNewtonsoftSupport();
        services.AddHttpsRedirection(options => options.HttpsPort = 7080);
        return services;
    }
}
