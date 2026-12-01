using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using WebStore.Tests.Infrastructure;
using WebStore.ViewModels.VM;

namespace WebStore.Tests.IntegrationTests;

[Trait("Category", "SqlServer")]
public sealed class ShopTests
{
    [Fact]
    public async Task Customer_checkout_preserves_delivery_prices_and_customer_only_access()
    {
        await using var host = new ApiTestHost();
        host.Start();
        await host.SeedAccountsAsync();
        host.Clock.Now = new DateTimeOffset(2026, 10, 24, 22, 30, 0, TimeSpan.Zero);
        var catalog = await host.Client.GetFromJsonAsync<JsonObject>("/api/catalog?search=Monitor&category=1");
        var publicProduct = Assert.Single(catalog!["products"]!.AsArray())!;
        Assert.Equal(1, publicProduct["id"]!.GetValue<int>());
        Assert.Equal(5, publicProduct["quantity"]!.GetValue<int>());
        Assert.Null(publicProduct["supplierId"]);
        Assert.Null(publicProduct["imageBytes"]);
        Assert.Equal(HttpStatusCode.Unauthorized, (await host.Client.GetAsync("/api/shop/orders")).StatusCode);

        const string firstEmail = "buyer@example.test";
        const string otherEmail = "other-buyer@example.test";
        await Register(host, firstEmail);
        await Register(host, otherEmail);
        using var duplicate = await host.Client.PostAsJsonAsync("/api/AccountApi/Register",
            new { firstName = "Jan", lastName = "Test", email = firstEmail.ToUpperInvariant(), host.Password });
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);

        await host.AuthorizeAsync(firstEmail);
        var session = await host.Client.GetFromJsonAsync<JsonObject>("/api/session");
        Assert.True(session!["isCustomer"]!.GetValue<bool>());
        Assert.False(session["isAdmin"]!.GetValue<bool>());
        Assert.Equal(HttpStatusCode.Forbidden, (await host.Client.GetAsync("/api/OrderApi")).StatusCode);
        var invalid = Checkout(2);
        invalid.Address.PostalCode = "00001";
        Assert.Equal(HttpStatusCode.BadRequest, (await host.Client.PostAsJsonAsync("/api/shop/orders", invalid)).StatusCode);
        var stale = Checkout(2);
        stale.Items[0].ExpectedUnitPrice = 9m;
        Assert.Equal(HttpStatusCode.Conflict, (await host.Client.PostAsJsonAsync("/api/shop/orders", stale)).StatusCode);
        Assert.Equal(5, Stock(host));

        var checkout = Checkout(2);
        var order = await Place(host, checkout);
        Assert.Equal(order.Id, (await Place(host, checkout)).Id);
        checkout.Items[0].Quantity = 1;
        Assert.Equal(HttpStatusCode.Conflict, (await host.Client.PostAsJsonAsync("/api/shop/orders", checkout)).StatusCode);
        Assert.Equal(3, Stock(host));
        Assert.Equal("Placed", order.Status);
        Assert.Equal(20m, order.TotalAmount);
        Assert.Equal(new DateTime(2026, 10, 28, 11, 0, 0, DateTimeKind.Utc), order.DeliveryDate);
        Assert.Equal("Polna", order.Delivery!.Street);
        Assert.Equal("courier", order.Delivery.DeliveryMethod);
        Assert.Equal("cashOnDelivery", order.Delivery.PaymentMethod);

        await host.AuthorizeAsync("admin@example.test");
        Assert.Equal(HttpStatusCode.Conflict,
            (await host.Client.PostAsJsonAsync("/api/InvoiceApi", TestEnvironment.Invoice(order.Id))).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await host.Client.DeleteAsync($"/api/OrderApi/{order.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, await SetStatus(host, order.Id, "Shipped"));
        Assert.Equal(HttpStatusCode.OK, await SetStatus(host, order.Id, "Processing"));
        Assert.Equal(HttpStatusCode.OK, await SetStatus(host, order.Id, "Shipped"));
        Assert.Equal(HttpStatusCode.Conflict, await SetStatus(host, order.Id, "Cancelled"));
        Assert.Equal(3, Stock(host));
        using var invoiceResponse = await host.Client.PostAsJsonAsync("/api/InvoiceApi", TestEnvironment.Invoice(order.Id));
        Assert.Equal(HttpStatusCode.Created, invoiceResponse.StatusCode);
        var invoice = (await invoiceResponse.Content.ReadFromJsonAsync<InvoiceVm>())!;
        Assert.Equal(20m, invoice.TotalAmount);
        var update = TestEnvironment.Product(1);
        update.Price = 17m;
        host.Data.Products.AddOrUpdateProduct(update);

        await host.AuthorizeAsync(otherEmail);
        Assert.Empty((await host.Client.GetFromJsonAsync<OrderVm[]>("/api/shop/orders"))!);
        Assert.Equal(HttpStatusCode.NotFound, (await host.Client.GetAsync($"/api/shop/orders/{order.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await host.Client.GetAsync($"/api/shop/orders/invoices/{invoice.Id}")).StatusCode);
        await host.AuthorizeAsync(firstEmail);
        var saved = Assert.Single((await host.Client.GetFromJsonAsync<OrderVm[]>("/api/shop/orders"))!);
        Assert.Equal("Shipped", saved.Status);
        Assert.Equal(invoice.Id, saved.InvoiceId);
        var line = Assert.Single(saved.Items);
        Assert.Equal("Monitor", line.ProductName);
        Assert.Equal(10m, line.UnitPrice);
        Assert.Equal(20m, (await host.Client.GetFromJsonAsync<InvoiceVm>($"/api/shop/orders/invoices/{invoice.Id}"))!.TotalAmount);
    }

    [Fact]
    public async Task Checkout_recovery_requires_ownership_and_returns_the_saved_order_at_zero_stock()
    {
        await using var host = new ApiTestHost();
        host.Start();
        const string buyer = "buyer@example.test";
        const string otherBuyer = "other-buyer@example.test";
        await Register(host, buyer);
        await Register(host, otherBuyer);
        host.Data.Products.SetStock(1, 1);
        var checkout = Checkout(1);
        var route = "/api/shop/orders/checkout/" + checkout.CheckoutKey;
        using var anonymous = await host.Client.GetAsync(route);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);

        await host.AuthorizeAsync(buyer);
        using var missing = await host.Client.GetAsync(route);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        var order = await Place(host, checkout);
        Assert.Equal(0, Stock(host));
        var product = TestEnvironment.Product(1);
        product.Price = 17m;
        host.Data.Products.AddOrUpdateProduct(product);

        await host.AuthorizeAsync(otherBuyer);
        using var fromOtherAccount = await host.Client.GetAsync(route);
        Assert.Equal(HttpStatusCode.NotFound, fromOtherAccount.StatusCode);
        await host.AuthorizeAsync(buyer);
        using var recovered = await host.Client.GetAsync(route);
        Assert.Equal(HttpStatusCode.OK, recovered.StatusCode);
        Assert.True(recovered.Headers.CacheControl?.NoStore);
        var saved = (await recovered.Content.ReadFromJsonAsync<OrderVm>())!;
        Assert.Equal(order.Id, saved.Id);
        Assert.Equal(10m, saved.TotalAmount);
        Assert.Equal("Polna", saved.Delivery!.Street);
        Assert.Equal(0, Stock(host));
        Assert.Equal(1, host.Data.InNewContext(db => db.Orders.Count()));
    }

    [Fact]
    public async Task Customer_can_register_with_an_apostrophe_in_email_and_sign_in_without_duplication()
    {
        await using var host = new ApiTestHost();
        host.Start();
        const string email = "jan.o'brien@example.test";
        var normalizedInput = " " + email.ToUpperInvariant() + " ";
        var replies = await Task.WhenAll(
            host.Client.PostAsJsonAsync("/api/AccountApi/Register",
                new { firstName = "Jan", lastName = "Test", email, host.Password }),
            host.Client.PostAsJsonAsync("/api/AccountApi/Register",
                new { firstName = "Jan", lastName = "Test", email = normalizedInput, host.Password }));
        try
        {
            Assert.Single(replies, reply => reply.StatusCode == HttpStatusCode.Created);
            Assert.Single(replies, reply => reply.StatusCode == HttpStatusCode.Conflict);
        }
        finally
        {
            foreach (var reply in replies) reply.Dispose();
        }
        Assert.Equal(1, host.Data.InNewContext(db => db.Customers.Count(customer => customer.NormalizedEmail == email.ToUpperInvariant())));
        await host.AuthorizeAsync(normalizedInput);
        var profile = (await host.Client.GetFromJsonAsync<JsonObject>("/api/session"))!;
        Assert.True(profile["isCustomer"]!.GetValue<bool>());
        Assert.False(profile["isAdmin"]!.GetValue<bool>());
    }

    [Fact]
    public async Task Customer_and_admin_compete_for_last_item_and_retry_cancellation_without_duplicating_stock()
    {
        await using var host = new ApiTestHost();
        host.Start();
        await host.SeedAccountsAsync();
        const string email = "buyer@example.test";
        await Register(host, email);
        var buyer = await host.AuthorizeAsync(email);
        var admin = await host.AuthorizeAsync();
        host.Data.Products.SetStock(1, 1);
        var manualOrder = TestEnvironment.Order();
        manualOrder.Items = [new() { ProductId = 1, Quantity = 1 }];
        using var customerRequest = Request(buyer, "/api/shop/orders", Checkout(1));
        using var adminRequest = Request(admin, "/api/OrderApi", manualOrder);
        var responses = await Task.WhenAll(host.Client.SendAsync(customerRequest), host.Client.SendAsync(adminRequest));
        try
        {
            var success = Assert.Single(responses, response => response.StatusCode == HttpStatusCode.Created);
            Assert.Single(responses, response => response.StatusCode == HttpStatusCode.Conflict);
            var order = (await success.Content.ReadFromJsonAsync<OrderVm>())!;
            Assert.Equal(0, Stock(host));
            Assert.Equal(1, host.Data.InNewContext(db => db.Orders.Count()));
            Assert.Equal(HttpStatusCode.OK, await SetStatus(host, order.Id, "Cancelled"));
            Assert.Equal(HttpStatusCode.OK, await SetStatus(host, order.Id, "Cancelled"));
            Assert.Equal(1, Stock(host));
            Assert.Equal(HttpStatusCode.Conflict, await SetStatus(host, order.Id, "Processing"));
        }
        finally
        {
            foreach (var response in responses) response.Dispose();
        }
    }

    private static CheckoutVm Checkout(int quantity) => new()
    {
        CheckoutKey = Guid.NewGuid(),
        Address = new() { Street = " Polna ", BuildingNumber = "7A", PostalCode = "00-001", City = "Warszawa" },
        Items = [new() { ProductId = 1, Quantity = quantity, ExpectedUnitPrice = 10m }]
    };

    private static async Task Register(ApiTestHost host, string email)
    {
        using var response = await host.Client.PostAsJsonAsync("/api/AccountApi/Register",
            new { firstName = "Anna", lastName = "Test", email, host.Password });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    private static async Task<OrderVm> Place(ApiTestHost host, CheckoutVm checkout)
    {
        using var response = await host.Client.PostAsJsonAsync("/api/shop/orders", checkout);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<OrderVm>())!;
    }

    private static async Task<HttpStatusCode> SetStatus(ApiTestHost host, int id, string status)
    {
        using var response = await host.Client.PutAsJsonAsync($"/api/OrderApi/{id}/status", new { status });
        return response.StatusCode;
    }

    private static HttpRequestMessage Request(string token, string path, object payload)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, path) { Content = JsonContent.Create(payload) };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return request;
    }

    private static int Stock(ApiTestHost host) =>
        host.Data.InNewContext(db => db.ProductStocks.Where(stock => stock.ProductId == 1).Sum(stock => stock.Quantity));
}
