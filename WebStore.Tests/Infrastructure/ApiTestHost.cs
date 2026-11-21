using System.Collections.Concurrent;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using WebStore.DAL.EF;
using WebStore.Model.DataModels;
using WebStore.ViewModels.VM;

namespace WebStore.Tests.Infrastructure;

public sealed class ApiTestHost : IAsyncDisposable
{
    public TestEnvironment Data { get; } = new(sqlServer: true);
    public MutableClock Clock { get; } = new();
    public string Key { get; } = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
    public string Password { get; } = "Aa1!" + Convert.ToHexString(RandomNumberGenerator.GetBytes(16));
    public CapturedLogs Logs { get; } = new();
    public WebApplicationFactory<Program> Factory { get; }
    public HttpClient Client { get; private set; } = null!;

    public ApiTestHost(string environment = "Development", Dictionary<string, string?>? settings = null,
        Action<IServiceCollection>? configure = null)
    {
        var config = new Dictionary<string, string?>
        {
            ["JwtOptions:Issuer"] = "WebStore.Tests", ["JwtOptions:Audience"] = "WebStore.Tests.Api",
            ["JwtOptions:SecretKey"] = Key, ["JwtOptions:TokenExpirationMinutes"] = "20",
            ["Bootstrap:Enabled"] = "false"
        };
        if (settings is not null) foreach (var pair in settings) config[pair.Key] = pair.Value;
        Factory = new TestFactory(Data.Db.Database.GetConnectionString()!, environment, config, Clock, Logs, configure);
    }

    public void Start() => Client = Factory.CreateClient(new WebApplicationFactoryClientOptions
    {
        BaseAddress = new Uri("https://localhost:7080"), AllowAutoRedirect = false, HandleCookies = false
    });

    public async Task SeedAccountsAsync()
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<int>>>();
        Assert.True((await roles.CreateAsync(new("Admin"))).Succeeded);
        Assert.True((await roles.CreateAsync(new("Reader"))).Succeeded);
        foreach (var (name, email, role) in new[]
        {
            ("auth-admin", "admin@example.test", "Admin"),
            ("auth-reader", "reader@example.test", "Reader"),
            ("auth-user", "user@example.test", "")
        })
        {
            var user = new User { UserName = name, Email = email, FirstName = "Test", LastName = "API", RegistrationDate = Clock.GetUtcNow().UtcDateTime };
            Assert.True((await users.CreateAsync(user, Password)).Succeeded);
            if (role.Length > 0) Assert.True((await users.AddToRoleAsync(user, role)).Succeeded);
        }
    }

    public async Task<HttpResponseMessage> LoginAsync(string email = "admin@example.test", string? password = null)
    {
        using var form = new MultipartFormDataContent
        {
            { new StringContent(email), "Login" }, { new StringContent(password ?? Password), "Password" }
        };
        return await Client.PostAsync("/api/AccountApi/Login", form);
    }

    public async Task<string> AuthorizeAsync(string email = "admin@example.test")
    {
        using var response = await LoginAsync(email);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<LoginResultVm>();
        Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result!.access_token);
        return result.access_token;
    }

    public async ValueTask DisposeAsync()
    {
        Client?.Dispose();
        await Factory.DisposeAsync();
        Data.Dispose();
    }

    public sealed class MutableClock : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = new(TestEnvironment.Now);
        public override DateTimeOffset GetUtcNow() => Now;
    }

    private sealed class TestFactory(string connection, string environment, Dictionary<string, string?> settings,
        MutableClock clock, CapturedLogs logs, Action<IServiceCollection>? configure) : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment(environment);
            builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(settings));
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<ApplicationDbContext>();
                services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
                services.RemoveAll<IDbContextOptionsConfiguration<ApplicationDbContext>>();
                services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connection));
                services.RemoveAll<TimeProvider>();
                services.AddSingleton<TimeProvider>(clock);
                services.AddLogging(logging => logging.AddProvider(logs));
                configure?.Invoke(services);
            });
        }
    }
}

public sealed class CapturedLogs : ILoggerProvider
{
    public ConcurrentQueue<string> Messages { get; } = new();
    public ILogger CreateLogger(string categoryName) => new Capture(Messages);
    public void Dispose() { }
    private sealed class Capture(ConcurrentQueue<string> messages) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            => messages.Enqueue(formatter(state, exception));
    }
}
