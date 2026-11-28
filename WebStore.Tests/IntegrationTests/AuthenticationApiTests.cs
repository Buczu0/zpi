using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using WebStore.Model.DataModels;
using WebStore.Tests.Infrastructure;
using WebStore.ViewModels.VM;

namespace WebStore.Tests.IntegrationTests;

[Trait("Category", "SqlServer")]
public sealed class AuthenticationApiTests
{
    [Fact]
    public async Task Email_login_issues_utc_jwt_without_cookie_and_does_not_log_secrets()
    {
        await using var host = new ApiTestHost();
        host.Start();
        await host.SeedAccountsAsync();
        using var response = await host.LoginAsync("  ADMIN@EXAMPLE.TEST  ");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(response.Headers.Contains("Set-Cookie"));
        Assert.True(response.Headers.CacheControl!.NoStore);
        var login = (await response.Content.ReadFromJsonAsync<LoginResultVm>())!;
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(login.access_token);
        Assert.Equal("2026-10-24T12:20:00Z", login.expires_in);
        Assert.Equal(host.Clock.Now.UtcDateTime.AddMinutes(20), jwt.ValidTo);
        Assert.Equal("WebStore.Tests", jwt.Issuer);
        Assert.Contains("WebStore.Tests.Api", jwt.Audiences);
        Assert.Contains(jwt.Claims, x => x.Type == "role" && x.Value == "Admin");
        Assert.All(new[] { "sub", "email", "name", "jti", "iat", "nbf", "exp" }, type => Assert.Contains(jwt.Claims, x => x.Type == type));
        using var invalid = await host.LoginAsync(password: host.Password + "wrong");
        using var missing = await host.LoginAsync("missing@example.test");
        Assert.Equal(HttpStatusCode.Unauthorized, invalid.StatusCode);
        var invalidBody = (await invalid.Content.ReadFromJsonAsync<JsonObject>())!;
        var missingBody = (await missing.Content.ReadFromJsonAsync<JsonObject>())!;
        Assert.Equal(invalidBody["title"]!.ToString(), missingBody["title"]!.ToString());
        Assert.Equal(HttpStatusCode.Unauthorized, missing.StatusCode);
        var logs = string.Join('\n', host.Logs.Messages);
        Assert.DoesNotContain(host.Password, logs);
        Assert.DoesNotContain(host.Key, logs);
        Assert.DoesNotContain(login.access_token, logs);
    }

    [Theory]
    [InlineData("", "")]
    [InlineData("not-an-email", "short")]
    [InlineData("a@b.c", "123456")]
    public async Task Invalid_form_returns_polish_validation_problem(string login, string password)
    {
        await using var host = new ApiTestHost(); host.Start();
        using var response = await host.LoginAsync(login, password);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType!.MediaType);
        Assert.Contains("Niepoprawne dane", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Duplicate_email_is_rejected_instead_of_selecting_an_account()
    {
        await using var host = new ApiTestHost(); host.Start(); await host.SeedAccountsAsync();
        await using var scope = host.Factory.Services.CreateAsyncScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        Assert.True((await users.CreateAsync(new User
        {
            UserName = "duplicate", Email = "ADMIN@example.test", FirstName = "Test", LastName = "Duplicate",
            RegistrationDate = host.Clock.Now.UtcDateTime
        }, host.Password)).Succeeded);
        using var response = await host.LoginAsync();
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData(null, 401)]
    [InlineData("reader@example.test", 403)]
    [InlineData("user@example.test", 403)]
    public async Task Every_business_operation_requires_admin(string? email, int expected)
    {
        await using var host = new ApiTestHost(); host.Start(); await host.SeedAccountsAsync();
        if (email is not null) await host.AuthorizeAsync(email);
        else host.Client.DefaultRequestHeaders.Add("Cookie", ".AspNetCore.Identity.Application=not-a-session");
        var operations = new List<(HttpMethod Method, string Path)>();
        foreach (var resource in new[] { "Product", "Order", "Invoice", "Store", "Address" })
        {
            var path = "/api/" + resource + "Api";
            operations.AddRange([(HttpMethod.Get, path), (HttpMethod.Get, path + "/1"), (HttpMethod.Post, path), (HttpMethod.Put, path), (HttpMethod.Delete, path + "/1")]);
        }
        operations.AddRange([(HttpMethod.Get, "/api/LookupsApi"), (HttpMethod.Put, "/api/StoreApi/2/employees/4"),
            (HttpMethod.Put, "/api/AddressApi/customer/1/defaults")]);
        foreach (var (method, path) in operations)
        {
            using var request = new HttpRequestMessage(method, path) { Content = JsonContent.Create(new { role = "Admin" }) };
            using var response = await host.Client.SendAsync(request);
            Assert.Equal(expected, (int)response.StatusCode);
            Assert.False(response.Headers.Contains("Location"));
            if (expected == 401) Assert.Contains(response.Headers.WwwAuthenticate, h => h.Scheme == "Bearer");
        }
        Assert.Equal(2, host.Data.InNewContext(db => db.Products.Count()));
        Assert.Equal(0, host.Data.InNewContext(db => db.Orders.Count()));
        Assert.Equal(1, host.Data.InNewContext(db => db.Employees.Single(x => x.Id == 4).StationaryStoreId));
    }

    [Theory]
    [InlineData("signature")]
    [InlineData("issuer")]
    [InlineData("audience")]
    [InlineData("future")]
    [InlineData("algorithm")]
    public async Task Invalid_tokens_are_rejected(string defect)
    {
        await using var host = new ApiTestHost(); host.Start();
        var key = defect == "signature" ? Convert.ToBase64String(RandomNumberGenerator.GetBytes(48)) : host.Key;
        var now = host.Clock.Now.UtcDateTime;
        var token = new JwtSecurityToken(defect == "issuer" ? "other" : "WebStore.Tests",
            defect == "audience" ? "other" : "WebStore.Tests.Api", [new Claim("role", "Admin")],
            defect == "future" ? now.AddMinutes(1) : now, now.AddMinutes(20),
            new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                defect == "algorithm" ? SecurityAlgorithms.HmacSha384 : SecurityAlgorithms.HmacSha256));
        host.Client.DefaultRequestHeaders.Authorization = new("Bearer", new JwtSecurityTokenHandler().WriteToken(token));
        using var response = await host.Client.GetAsync("/api/ProductApi");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Token_expires_at_exact_boundary_without_waiting_or_clock_skew()
    {
        await using var host = new ApiTestHost(); host.Start(); await host.SeedAccountsAsync();
        await host.AuthorizeAsync();
        host.Clock.Now += TimeSpan.FromMinutes(20) - TimeSpan.FromSeconds(1);
        Assert.Equal(HttpStatusCode.OK, (await host.Client.GetAsync("/api/ProductApi")).StatusCode);
        host.Clock.Now += TimeSpan.FromSeconds(1);
        Assert.Equal(HttpStatusCode.Unauthorized, (await host.Client.GetAsync("/api/ProductApi")).StatusCode);
    }
}
