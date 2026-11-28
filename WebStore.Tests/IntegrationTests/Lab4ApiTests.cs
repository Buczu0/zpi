using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using WebStore.Tests.Infrastructure;
using WebStore.ViewModels.VM;

namespace WebStore.Tests.IntegrationTests;

[Trait("Category", "SqlServer")]
public sealed class Lab4ApiTests
{
    [Fact]
    public async Task Address_referenced_from_either_default_is_preserved_until_links_are_removed()
    {
        await using var host = new ApiTestHost();
        host.Start();
        await host.SeedAccountsAsync();
        await host.AuthorizeAsync();
        var billing = host.Data.Addresses.AddOrUpdateAddress(TestEnvironment.Address());
        var shipping = host.Data.Addresses.AddOrUpdateAddress(TestEnvironment.Address());
        host.Data.Addresses.SetCustomerAddresses(1, billing.Id, shipping.Id);

        foreach (var address in new[] { billing, shipping })
        {
            using var blocked = await host.Client.DeleteAsync("/api/AddressApi/" + address.Id);
            Assert.Equal(HttpStatusCode.Conflict, blocked.StatusCode);
        }
        var customer = host.Data.InNewContext(db => db.Customers.Single(x => x.Id == 1));
        Assert.Equal(billing.Id, customer.BillingAddressId);
        Assert.Equal(shipping.Id, customer.ShippingAddressId);

        host.Data.Addresses.SetCustomerAddresses(1, null, null);
        var path = "/api/AddressApi/" + billing.Id;
        using var deleted = await host.Client.DeleteAsync(path);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        using var missing = await host.Client.DeleteAsync(path);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.True(host.Data.InNewContext(db => db.Addresses.Any(x => x.Id == shipping.Id)));
    }

    [Fact]
    public async Task Employee_and_address_each_prevent_store_removal()
    {
        await using var host = new ApiTestHost();
        host.Start();
        await host.SeedAccountsAsync();
        await host.AuthorizeAsync();
        var address = host.Data.Addresses.AddOrUpdateAddress(TestEnvironment.Address(customerId: null, storeId: 2));

        foreach (var id in new[] { 1, 2 })
        {
            using var blocked = await host.Client.DeleteAsync("/api/StoreApi/" + id);
            Assert.Equal(HttpStatusCode.Conflict, blocked.StatusCode);
        }
        Assert.Equal(2, host.Data.InNewContext(db => db.Stores.Count()));
        Assert.Equal(1, host.Data.InNewContext(db => db.Employees.Single(x => x.Id == 4).StationaryStoreId));
        Assert.Equal(2, host.Data.InNewContext(db => db.Addresses.Single(x => x.Id == address.Id).StationaryStoreId));

        using var addressDeleted = await host.Client.DeleteAsync("/api/AddressApi/" + address.Id);
        Assert.Equal(HttpStatusCode.NoContent, addressDeleted.StatusCode);
        using var storeDeleted = await host.Client.DeleteAsync("/api/StoreApi/2");
        Assert.Equal(HttpStatusCode.NoContent, storeDeleted.StatusCode);
        using var missing = await host.Client.DeleteAsync("/api/StoreApi/2");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Removing_an_unbilled_order_deletes_only_the_order_and_its_lines()
    {
        await using var host = new ApiTestHost();
        host.Start();
        await host.SeedAccountsAsync();
        await host.AuthorizeAsync();
        var order = host.Data.Orders.AddOrUpdateOrder(TestEnvironment.Order());
        var path = "/api/OrderApi/" + order.Id;

        using var deleted = await host.Client.DeleteAsync(path);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        using var missing = await host.Client.DeleteAsync(path);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal((0, 0, 2, 2, 2), host.Data.InNewContext(db =>
            (db.Orders.Count(), db.OrderProducts.Count(), db.Customers.Count(), db.Products.Count(), db.ProductStocks.Count())));
    }

    [Fact]
    public async Task Archiving_an_invoice_preserves_history_and_reserves_its_number()
    {
        await using var host = new ApiTestHost();
        host.Start();
        await host.SeedAccountsAsync();
        await host.AuthorizeAsync();
        var order = host.Data.Orders.AddOrUpdateOrder(TestEnvironment.Order());
        var model = TestEnvironment.Invoice(order.Id);
        var invoice = host.Data.Invoices.AddOrUpdateInvoice(model);
        var path = "/api/InvoiceApi/" + invoice.Id;

        using var billed = await host.Client.DeleteAsync("/api/OrderApi/" + order.Id);
        Assert.Equal(HttpStatusCode.Conflict, billed.StatusCode);
        using var archived = await host.Client.DeleteAsync(path);
        Assert.Equal(HttpStatusCode.NoContent, archived.StatusCode);
        using var retried = await host.Client.DeleteAsync(path);
        Assert.Equal(HttpStatusCode.NoContent, retried.StatusCode);
        using var missing = await host.Client.DeleteAsync("/api/InvoiceApi/999999");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Empty((await host.Client.GetFromJsonAsync<List<InvoiceVm>>("/api/InvoiceApi"))!);
        var read = (await host.Client.GetFromJsonAsync<InvoiceVm>(path))!;
        Assert.True(read.IsArchived);
        Assert.Equal((invoice.Number, invoice.IssueDate, invoice.TotalAmount), (read.Number, read.IssueDate, read.TotalAmount));
        Assert.Equal(invoice.OrderIds, read.OrderIds);
        Assert.True(host.Data.InNewContext(db => db.Invoices.Single(x => x.Id == invoice.Id).IsArchived));
        Assert.Equal(invoice.Id, host.Data.InNewContext(db => db.Orders.Single(x => x.Id == order.Id).InvoiceId));

        model.Id = invoice.Id;
        model.Number = "FV/EDYCJA";
        using var update = await host.Client.PutAsJsonAsync("/api/InvoiceApi", model);
        Assert.Equal(HttpStatusCode.Conflict, update.StatusCode);
        var freeOrder = host.Data.Orders.AddOrUpdateOrder(TestEnvironment.Order());
        using var sameNumber = await host.Client.PostAsJsonAsync("/api/InvoiceApi", TestEnvironment.Invoice(freeOrder.Id));
        Assert.Equal(HttpStatusCode.Conflict, sameNumber.StatusCode);
        using var stillBilled = await host.Client.DeleteAsync("/api/OrderApi/" + order.Id);
        Assert.Equal(HttpStatusCode.Conflict, stillBilled.StatusCode);
        Assert.Equal(2, host.Data.InNewContext(db => db.OrderProducts.Count(x => x.OrderId == order.Id)));
    }

    [Fact]
    public async Task Lookups_return_only_labels_and_ids_for_relations()
    {
        await using var host = new ApiTestHost();
        host.Start();
        await host.SeedAccountsAsync();
        await host.AuthorizeAsync();
        var lookups = (await host.Client.GetFromJsonAsync<LookupsVm>("/api/LookupsApi"))!;
        Assert.Equal([new LookupOptionVm(1, "Elektronika")], lookups.Categories);
        Assert.Equal([new LookupOptionVm(3, "Adam Dostawca")], lookups.Suppliers);
        Assert.Equal([new LookupOptionVm(2, "Jan Kowalski"), new LookupOptionVm(1, "Anna Nowak")], lookups.Customers);
    }

    [Fact]
    public void Archive_migration_keeps_an_existing_invoice_active_and_linked()
    {
        using var data = new TestEnvironment(sqlServer: true);
        var db = data.Db;
        db.GetService<IMigrator>().Migrate("20261024131757_InitialCreate");
        var day = TestEnvironment.Now;
        db.Database.ExecuteSqlInterpolated($"""
            INSERT INTO Invoices (Number, IssueDate, TotalAmount) VALUES ({"FV/PRZED-MIGRACJA"}, {day}, {25m});
            INSERT INTO Orders (CustomerId, InvoiceId, OrderDate, DeliveryDate, TrackingNumber, TotalAmount)
            SELECT 1, Id, {day}, {day.AddDays(1)}, 0, {25m}
            FROM Invoices WHERE Number = {"FV/PRZED-MIGRACJA"};
            """);

        db.Database.Migrate();

        var invoice = data.InNewContext(context => context.Invoices.Include(x => x.Orders).Single());
        Assert.False(invoice.IsArchived);
        Assert.Equal(("FV/PRZED-MIGRACJA", day, 25m), (invoice.Number, invoice.IssueDate, invoice.TotalAmount));
        Assert.Equal(invoice.Id, Assert.Single(invoice.Orders).InvoiceId);
    }
}
