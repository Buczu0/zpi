using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using WebStore.Tests.Infrastructure;
using WebStore.ViewModels.VM;

namespace WebStore.Tests.IntegrationTests;

[Trait("Category", "SqlServer")]
public sealed class BusinessApiTests
{
    private static JsonNode Body(object value) => JsonSerializer.SerializeToNode(value, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;

    [Theory]
    [InlineData("Product")]
    [InlineData("Order")]
    [InlineData("Invoice")]
    [InlineData("Store")]
    [InlineData("Address")]
    public async Task Each_resource_supports_read_create_update_and_http_validation(string resource)
    {
        await using var host = new ApiTestHost(); host.Start(); await host.SeedAccountsAsync(); await host.AuthorizeAsync();
        if (resource == "Order") host.Data.Products.SetStock(2, 1);
        var input = resource switch
        {
            "Product" => Body(TestEnvironment.Product()),
            "Order" => Body(TestEnvironment.Order()),
            "Invoice" => Body(TestEnvironment.Invoice(host.Data.LegacyOrder().Id)),
            "Store" => Body(new AddOrUpdateStoreVm { Name = "Nowy sklep" }),
            _ => Body(TestEnvironment.Address())
        };
        var url = "/api/" + resource + "Api";
        using var initial = await host.Client.GetAsync(url);
        Assert.Equal(HttpStatusCode.OK, initial.StatusCode);
        var before = (await initial.Content.ReadFromJsonAsync<JsonArray>())!;
        if (resource is "Invoice" or "Address") Assert.Empty(before);
        using var created = await host.Client.PostAsJsonAsync(url, input);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var result = (await created.Content.ReadFromJsonAsync<JsonObject>())!;
        var id = result["id"]!.GetValue<int>();
        Assert.EndsWith(url + "/" + id, created.Headers.Location!.ToString());
        using var byLocation = await host.Client.GetAsync(created.Headers.Location);
        Assert.Equal(HttpStatusCode.OK, byLocation.StatusCode);
        Assert.True(JsonNode.DeepEquals(result, await byLocation.Content.ReadFromJsonAsync<JsonObject>()));
        input["id"] = id;
        using var duplicatePost = await host.Client.PostAsJsonAsync(url, input);
        await Problem(duplicatePost, 400);
        switch (resource)
        {
            case "Product": input["name"] = "Produkt zmieniony"; break;
            case "Order": input["trackingNumber"] = 123; break;
            case "Invoice": input["number"] = "FV/ZMIANA"; break;
            case "Store": input["name"] = "Sklep zmieniony"; break;
            case "Address": input["city"] = "Kraków"; break;
        }
        using var update = await host.Client.PutAsJsonAsync(url, input);
        Assert.Equal(HttpStatusCode.OK, update.StatusCode);
        var updated = (await update.Content.ReadFromJsonAsync<JsonObject>())!;
        Assert.Equal(id, updated["id"]!.GetValue<int>());
        var field = resource switch { "Order" => "trackingNumber", "Invoice" => "number", "Address" => "city", _ => "name" };
        Assert.True(JsonNode.DeepEquals(input[field], updated[field]));
        foreach (var badId in new int?[] { null, 0, -1 })
        {
            input["id"] = badId;
            using var rejected = await host.Client.PutAsJsonAsync(url, input);
            await Problem(rejected, 400);
        }
        input.AsObject().Remove("id");
        using var missingId = await host.Client.PutAsJsonAsync(url, input);
        await Problem(missingId, 400);
        input["id"] = 999999;
        using var notFoundUpdate = await host.Client.PutAsJsonAsync(url, input); await Problem(notFoundUpdate, 404);
        using var notFound = await host.Client.GetAsync(url + "/999999"); await Problem(notFound, 404);
        foreach (var invalidId in new[] { "0", "-1" })
        {
            using var invalid = await host.Client.GetAsync(url + "/" + invalidId); await Problem(invalid, 400);
        }
        Assert.Equal(HttpStatusCode.NotFound, (await host.Client.GetAsync(url + "/abc")).StatusCode);
        foreach (var json in new[] { "{broken", "null", "{}" })
        {
            using var invalid = await host.Client.PostAsync(url, new StringContent(json, Encoding.UTF8, "application/json"));
            await Problem(invalid, 400);
        }
        using var listResponse = await host.Client.GetAsync(url);
        var list = (await listResponse.Content.ReadFromJsonAsync<JsonArray>())!;
        Assert.Equal(before.Count + 1, list.Count);
        var ids = list.Select(x => x!["id"]!.GetValue<int>()).ToArray();
        Assert.Equal(ids.OrderBy(x => x), ids);
        if (resource != "Product")
            Assert.Equal(resource == "Order" ? HttpStatusCode.Conflict : HttpStatusCode.NoContent,
                (await host.Client.DeleteAsync(url + "/" + id)).StatusCode);
    }

    [Theory]
    [InlineData("price")]
    [InlineData("weight")]
    [InlineData("categoryId")]
    [InlineData("supplierId")]
    public async Task Product_writes_reject_a_missing_required_number_without_changing_data(string field)
    {
        await using var host = new ApiTestHost();
        host.Start();
        await host.SeedAccountsAsync();
        await host.AuthorizeAsync();

        const string url = "/api/ProductApi";
        const int existingId = 1;
        var productsBefore = await host.Client.GetFromJsonAsync<JsonArray>(url);
        var productBefore = await host.Client.GetFromJsonAsync<JsonObject>($"{url}/{existingId}");
        var input = Body(TestEnvironment.Product()).AsObject();
        input.Remove(field);

        using var create = await host.Client.PostAsJsonAsync(url, input);
        await Problem(create, 400);
        input["id"] = existingId;
        using var update = await host.Client.PutAsJsonAsync(url, input);
        await Problem(update, 400);

        var productAfter = await host.Client.GetFromJsonAsync<JsonObject>($"{url}/{existingId}");
        var productsAfter = await host.Client.GetFromJsonAsync<JsonArray>(url);
        Assert.True(JsonNode.DeepEquals(productBefore, productAfter));
        Assert.True(JsonNode.DeepEquals(productsBefore, productsAfter));
    }

    [Fact]
    public async Task Product_writes_accept_explicit_zero_price_and_weight()
    {
        await using var host = new ApiTestHost();
        host.Start();
        await host.SeedAccountsAsync();
        await host.AuthorizeAsync();

        var input = TestEnvironment.Product();
        input.Price = 0;
        input.Weight = 0;
        var created = await Create<ProductVm>(host, "Product", input);
        Assert.Equal(0m, created.Price);
        Assert.Equal(0f, created.Weight);

        input.Id = 1;
        using var update = await host.Client.PutAsJsonAsync("/api/ProductApi", input);
        Assert.Equal(HttpStatusCode.OK, update.StatusCode);
        var saved = await host.Client.GetFromJsonAsync<ProductVm>("/api/ProductApi/1");
        Assert.Equal(0m, saved!.Price);
        Assert.Equal(0f, saved.Weight);
    }

    [Fact]
    public async Task Product_details_put_preserves_an_image_replaced_after_the_initial_read()
    {
        await using var host = new ApiTestHost();
        host.Start();
        await host.SeedAccountsAsync();
        await host.AuthorizeAsync();

        const string url = "/api/ProductApi";
        const int id = 1;
        var original = (await host.Client.GetFromJsonAsync<ProductVm>($"{url}/{id}"))!;
        var historical = host.Data.LegacyOrder();
        var descriptionEdit = Body(TestEnvironment.Product(id)).AsObject();
        descriptionEdit["description"] = "Nowy opis ze starszego formularza";
        descriptionEdit.Remove("imageBytes");

        var imageEdit = TestEnvironment.Product(id);
        imageEdit.ImageBytes = [11, 22, 33];
        using var replacement = await host.Client.PutAsJsonAsync(url, imageEdit);
        Assert.Equal(HttpStatusCode.OK, replacement.StatusCode);
        Assert.NotEqual(original.ImageBytes, imageEdit.ImageBytes);

        using var details = await host.Client.PutAsJsonAsync(url, descriptionEdit);
        Assert.Equal(HttpStatusCode.OK, details.StatusCode);
        var updated = (await details.Content.ReadFromJsonAsync<ProductVm>())!;
        var saved = (await host.Client.GetFromJsonAsync<ProductVm>($"{url}/{id}"))!;
        Assert.Equal(imageEdit.ImageBytes, updated.ImageBytes);
        Assert.Equal(imageEdit.ImageBytes, saved.ImageBytes);
        Assert.Equal("Nowy opis ze starszego formularza", saved.Description);
        Assert.Equal(original.Quantity, saved.Quantity);
        Assert.Equal(original.Price, host.Data.InNewContext(db => db.OrderProducts
            .Single(x => x.OrderId == historical.Id && x.ProductId == id).UnitPrice));
    }

    [Fact]
    public async Task Product_writes_require_an_image_for_creation_and_reject_invalid_explicit_images()
    {
        await using var host = new ApiTestHost();
        host.Start();
        await host.SeedAccountsAsync();
        await host.AuthorizeAsync();

        const string url = "/api/ProductApi";
        const int id = 1;
        var before = await host.Client.GetFromJsonAsync<JsonArray>(url);
        var input = Body(TestEnvironment.Product()).AsObject();
        input.Remove("imageBytes");
        using var missingImage = await host.Client.PostAsJsonAsync(url, input);
        await Problem(missingImage, 400);

        foreach (var invalid in new string?[] { null, "", "niepoprawne!" })
        {
            input["imageBytes"] = invalid;
            input.Remove("id");
            using var create = await host.Client.PostAsJsonAsync(url, input);
            await Problem(create, 400);
            input["id"] = id;
            using var update = await host.Client.PutAsJsonAsync(url, input);
            await Problem(update, 400);
        }

        input.Remove("imageBytes");
        input["id"] = 999999;
        using var missingProduct = await host.Client.PutAsJsonAsync(url, input);
        await Problem(missingProduct, 404);
        Assert.True(JsonNode.DeepEquals(before, await host.Client.GetFromJsonAsync<JsonArray>(url)));
    }

    [Fact]
    public async Task Product_delete_preserves_related_data_and_rejects_even_zero_stock()
    {
        await using var host = new ApiTestHost(); host.Start(); await host.SeedAccountsAsync(); await host.AuthorizeAsync();
        var free = host.Data.Products.AddOrUpdateProduct(TestEnvironment.Product());
        Assert.Equal(HttpStatusCode.NoContent, (await host.Client.DeleteAsync("/api/ProductApi/" + free.Id)).StatusCode);
        await Problem(await host.Client.GetAsync("/api/ProductApi/" + free.Id), 404);
        await Problem(await host.Client.DeleteAsync("/api/ProductApi/" + free.Id), 404);
        Assert.Null(host.Data.Products.GetProduct(x => x.Id == free.Id));
        Assert.Equal(1, host.Data.InNewContext(db => db.Suppliers.Count()));
        Assert.Equal(1, host.Data.InNewContext(db => db.Categories.Count()));
        var zeroStock = host.Data.Products.AddOrUpdateProduct(TestEnvironment.Product());
        host.Data.Db.ProductStocks.Add(new() { ProductId = zeroStock.Id, Quantity = 0 }); host.Data.Db.SaveChanges();
        var order = host.Data.LegacyOrder();
        foreach (var id in new[] { 1, 2, zeroStock.Id })
        {
            await Problem(await host.Client.DeleteAsync("/api/ProductApi/" + id), 409);
            Assert.Throws<InvalidOperationException>(() => host.Data.Products.DeleteProduct(id));
            Assert.NotNull(host.Data.Products.GetProduct(x => x.Id == id));
        }
        Assert.Equal(3, host.Data.InNewContext(db => db.ProductStocks.Count()));
        Assert.Equal(2, host.Data.InNewContext(db => db.OrderProducts.Count()));
        Assert.Equal(25m, host.Data.Orders.GetOrder(x => x.Id == order.Id)!.TotalAmount);
        Assert.Throws<ArgumentException>(() => host.Data.Products.DeleteProduct(0));
        Assert.Throws<KeyNotFoundException>(() => host.Data.Products.DeleteProduct(999999));
        var another = host.Data.Products.AddOrUpdateProduct(TestEnvironment.Product());
        host.Data.Products.DeleteProduct(another.Id);
        Assert.Null(host.Data.InNewContext(db => db.Products.SingleOrDefault(x => x.Id == another.Id)));
    }

    [Fact]
    public async Task Order_and_invoice_http_flow_preserves_amounts_and_rejects_domain_conflicts()
    {
        await using var host = new ApiTestHost(); host.Start(); await host.SeedAccountsAsync(); await host.AuthorizeAsync();
        host.Data.Products.SetStock(2, 10);
        var first = await Create<OrderVm>(host, "Order", TestEnvironment.Order());
        Assert.Equal(25m, first.TotalAmount);
        var update = TestEnvironment.Order(first.Id); update.Items = [new() { ProductId = 2, Quantity = 3 }];
        using var updatedResponse = await host.Client.PutAsJsonAsync("/api/OrderApi", update);
        var updated = (await updatedResponse.Content.ReadFromJsonAsync<OrderVm>())!;
        Assert.Equal(15m, updated.TotalAmount); Assert.Equal(first.OrderDate, updated.OrderDate);
        var second = await Create<OrderVm>(host, "Order", TestEnvironment.Order());
        var otherClient = await Create<OrderVm>(host, "Order", TestEnvironment.Order(customerId: 2));
        host.Data.ShipOrder(first.Id);
        host.Data.ShipOrder(second.Id);
        host.Data.ShipOrder(otherClient.Id);
        await Problem(await host.Client.PostAsJsonAsync("/api/InvoiceApi", TestEnvironment.Invoice(first.Id, otherClient.Id)), 409);
        var invoice = await Create<InvoiceVm>(host, "Invoice", TestEnvironment.Invoice(first.Id, second.Id));
        Assert.Equal(40m, invoice.TotalAmount); Assert.Equal("FV/01", invoice.Number);
        await Problem(await host.Client.PutAsJsonAsync("/api/OrderApi", update), 409);
        var reinvoice = TestEnvironment.Invoice(first.Id); reinvoice.Number = "FV/NEW";
        await Problem(await host.Client.PostAsJsonAsync("/api/InvoiceApi", reinvoice), 409);
        await Problem(await host.Client.PostAsJsonAsync("/api/InvoiceApi", TestEnvironment.Invoice(otherClient.Id)), 409);
        var invoiceUpdate = TestEnvironment.Invoice(first.Id, second.Id); invoiceUpdate.Id = invoice.Id; invoiceUpdate.Number = "FV/HEADER";
        Assert.Equal(HttpStatusCode.OK, (await host.Client.PutAsJsonAsync("/api/InvoiceApi", invoiceUpdate)).StatusCode);
        invoiceUpdate.OrderIds = [first.Id];
        await Problem(await host.Client.PutAsJsonAsync("/api/InvoiceApi", invoiceUpdate), 409);
        var missing = TestEnvironment.Order(); missing.CustomerId = 999999;
        await Problem(await host.Client.PostAsJsonAsync("/api/OrderApi", missing), 404);
        missing.CustomerId = 1; missing.Items[0].ProductId = 999999;
        await Problem(await host.Client.PostAsJsonAsync("/api/OrderApi", missing), 404);
        var invalid = TestEnvironment.Order(); invalid.Items[0].Quantity = 0;
        await Problem(await host.Client.PostAsJsonAsync("/api/OrderApi", invalid), 400);
        var missingInvoice = TestEnvironment.Invoice(999999); missingInvoice.Number = "FV/MISSING";
        await Problem(await host.Client.PostAsJsonAsync("/api/InvoiceApi", missingInvoice), 404);
        var product = TestEnvironment.Product(2); product.Price = 99;
        Assert.Equal(HttpStatusCode.OK, (await host.Client.PutAsJsonAsync("/api/ProductApi", product)).StatusCode);
        var finalInvoice = await host.Client.GetFromJsonAsync<InvoiceVm>("/api/InvoiceApi/" + invoice.Id);
        Assert.Equal(40m, finalInvoice!.TotalAmount);
        Assert.Equal(5m, (await host.Client.GetFromJsonAsync<OrderVm>("/api/OrderApi/" + first.Id))!.Items.Single().UnitPrice);
        Assert.Equal(6, host.Data.InNewContext(db => db.ProductStocks.Sum(x => x.Quantity)));
        Assert.Null(host.Data.Orders.GetOrder(x => x.Id == otherClient.Id)!.InvoiceId);
    }

    [Fact]
    public async Task Store_and_address_assignments_validate_types_and_owners_atomically()
    {
        await using var host = new ApiTestHost(); host.Start(); await host.SeedAccountsAsync(); await host.AuthorizeAsync();
        Assert.Equal(HttpStatusCode.NoContent, (await host.Client.PutAsJsonAsync("/api/StoreApi/2/employees/4", new { })).StatusCode);
        Assert.Contains(4, (await host.Client.GetFromJsonAsync<StoreVm>("/api/StoreApi/2"))!.EmployeeIds);
        Assert.DoesNotContain(4, (await host.Client.GetFromJsonAsync<StoreVm>("/api/StoreApi/1"))!.EmployeeIds);
        foreach (var route in new[] { "1/employees/1", "1/employees/99999", "99999/employees/4" })
            await Problem(await host.Client.PutAsJsonAsync("/api/StoreApi/" + route, new { }), 404);
        await Problem(await host.Client.PutAsJsonAsync("/api/StoreApi/0/employees/4", new { }), 400);
        var own = await Create<AddressVm>(host, "Address", TestEnvironment.Address());
        var other = await Create<AddressVm>(host, "Address", TestEnvironment.Address(2));
        var shop = await Create<AddressVm>(host, "Address", TestEnvironment.Address(null, 2));
        var defaults = new SetCustomerAddressesVm { BillingAddressId = own.Id, ShippingAddressId = own.Id };
        var url = "/api/AddressApi/customer/1/defaults";
        using var response = await host.Client.PutAsJsonAsync(url, defaults);
        var addresses = (await response.Content.ReadFromJsonAsync<CustomerAddressesVm>())!;
        Assert.Equal(own.Id, addresses.BillingAddress!.Id); Assert.Equal(own.Id, addresses.ShippingAddress!.Id);
        defaults.ShippingAddressId = other.Id; defaults.BillingAddressId = null;
        await Problem(await host.Client.PutAsJsonAsync(url, defaults), 409);
        Assert.Equal(own.Id, host.Data.InNewContext(db => db.Customers.Single(x => x.Id == 1).BillingAddressId));
        defaults.ShippingAddressId = 999999;
        await Problem(await host.Client.PutAsJsonAsync(url, defaults), 404);
        var edit = TestEnvironment.Address(2); edit.Id = own.Id;
        await Problem(await host.Client.PutAsJsonAsync("/api/AddressApi", edit), 409);
        var twoOwners = TestEnvironment.Address(1, 1);
        await Problem(await host.Client.PostAsJsonAsync("/api/AddressApi", twoOwners), 400);
        await Problem(await host.Client.PostAsJsonAsync("/api/AddressApi", TestEnvironment.Address(null, null)), 400);
        await Problem(await host.Client.PostAsJsonAsync("/api/AddressApi", TestEnvironment.Address(999999)), 404);
        var clear = await host.Client.PutAsJsonAsync(url, new SetCustomerAddressesVm());
        var cleared = (await clear.Content.ReadFromJsonAsync<CustomerAddressesVm>())!;
        Assert.Null(cleared.BillingAddress); Assert.Null(cleared.ShippingAddress);
        Assert.Contains((await host.Client.GetFromJsonAsync<StoreVm>("/api/StoreApi/2"))!.Addresses, a => a.Id == shop.Id);
        Assert.Equal(2, host.Data.InNewContext(db => db.Employees.Single(x => x.Id == 4).StationaryStoreId));
    }

    private static async Task<T> Create<T>(ApiTestHost host, string resource, object input)
    {
        using var response = await host.Client.PostAsJsonAsync("/api/" + resource + "Api", input);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<T>())!;
    }

    internal static async Task Problem(HttpResponseMessage response, int status)
    {
        Assert.Equal(status, (int)response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType!.MediaType);
        var body = (await response.Content.ReadFromJsonAsync<JsonObject>())!;
        Assert.Equal(status, body["status"]!.GetValue<int>());
        Assert.False(string.IsNullOrWhiteSpace(body["title"]!.GetValue<string>()));
    }
}
