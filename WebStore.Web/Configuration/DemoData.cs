using System.Data;
using Microsoft.EntityFrameworkCore;
using WebStore.DAL.EF;
using WebStore.Model.DataModels;

namespace WebStore.Web.Configuration;

internal static class DemoData
{
    private const string CategoryName = "Lab4 · Wyposażenie demonstracyjne";

    public static async Task SeedAsync(ApplicationDbContext db, TimeProvider clock)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        if (await db.Categories.AnyAsync(x => x.Name == CategoryName))
        {
            await transaction.CommitAsync();
            return;
        }

        var now = clock.GetUtcNow().UtcDateTime;
        var customer = new Customer
        {
            FirstName = "Anna", LastName = "Demo", RegistrationDate = now
        };
        var supplier = new Supplier
        {
            FirstName = "Jan", LastName = "Demo", RegistrationDate = now
        };
        var stores = Enumerable.Range(1, 6)
            .Select(number => new StationaryStore { Name = $"Sklep demo {number}" }).ToArray();
        var defaultAddress = new Address
        {
            Customer = customer, Street = "Przykładowa", BuildingNumber = "12A",
            PostalCode = "00-001", City = "Warszawa", Country = "Polska"
        };
        var storeAddress = new Address
        {
            StationaryStore = stores[0], Street = "Testowa", BuildingNumber = "7",
            PostalCode = "30-001", City = "Kraków", Country = "Polska"
        };
        db.Categories.Add(new Category { Name = CategoryName });
        db.Suppliers.Add(supplier);
        db.Stores.AddRange(stores);
        db.Addresses.AddRange(defaultAddress, storeAddress);
        await db.SaveChangesAsync();

        customer.ShippingAddressId = defaultAddress.Id;
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}
