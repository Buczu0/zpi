using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WebStore.DAL.EF;
using WebStore.Model.DataModels;

namespace WebStore.Web.Configuration;

internal static class ShopDemoData
{
    private const string Catalog = "WebStoreDemo";
    private const string Marker = "webstore:sprint06-demo";
    private const string SeedCategory = "Wydruki fotograficzne";

    public static async Task SeedAsync(IServiceProvider services, IConfiguration config, IHostEnvironment environment)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        var connection = new SqlConnectionStringBuilder(db.Database.GetConnectionString());
        var name = connection.InitialCatalog;
        var dedicated = name.Equals(Catalog, StringComparison.OrdinalIgnoreCase)
            || (name.StartsWith(Catalog + "_", StringComparison.OrdinalIgnoreCase)
                && name.Length > Catalog.Length + 1 && name[(Catalog.Length + 1)..].All(char.IsAsciiLetterOrDigit));
        if (!environment.IsDevelopment() || !dedicated || !string.IsNullOrEmpty(connection.AttachDBFilename)
            || config.GetValue<bool>("Bootstrap:Enabled") || config.GetValue<bool>("DemoData:Enabled")
            || config.GetValue<bool>("Lab5Demo:Enabled"))
            throw new InvalidOperationException("ShopDemo wymaga Development, wydzielonej bazy WebStoreDemo i wyłączonych pozostałych inicjalizacji.");

        var accounts = new[] { ("Admin", "Ola", "Administrator"), ("A", "Alicja", "Demo"),
            ("B", "Bartek", "Demo"), ("C", "Celina", "Demo") }
            .Select(account => ReadAccount(config, account.Item1, account.Item2, account.Item3)).ToArray();
        if (accounts.Select(account => account.Email).Distinct(StringComparer.OrdinalIgnoreCase).Count() != accounts.Length)
            throw new InvalidOperationException("Konta demonstracyjne wymagają różnych e-maili.");

        await db.Database.MigrateAsync();
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var users = services.GetRequiredService<UserManager<User>>();
        var roles = services.GetRequiredService<RoleManager<IdentityRole<int>>>();
        if (!await roles.RoleExistsAsync("Admin")) Require(await roles.CreateAsync(new IdentityRole<int>("Admin")));
        var now = services.GetRequiredService<TimeProvider>().GetUtcNow().UtcDateTime;
        var saved = new Dictionary<string, User>();
        foreach (var account in accounts)
            saved.Add(account.Key, await EnsureAccountAsync(users, account, now));

        if (!await db.Categories.AnyAsync(category => category.Name == SeedCategory))
            await AddSampleDataAsync(db, (Customer)saved["A"], saved["B"], saved["C"], now);
        await transaction.CommitAsync();
    }

    private static async Task<User> EnsureAccountAsync(UserManager<User> users, DemoAccount account, DateTime now)
    {
        var admin = account.Key == "Admin";
        var userName = "webstore-demo-" + account.Key;
        var normalized = users.NormalizeName(userName);
        var emailKey = users.NormalizeEmail(account.Email);
        var found = await users.Users.Where(user => user.NormalizedUserName == normalized || user.NormalizedEmail == emailKey).ToListAsync();
        if (found.Count != 0)
        {
            var existing = found[0];
            if (found.Count != 1 || existing.NormalizedUserName != normalized || existing.NormalizedEmail != emailKey
                || (!admin && existing is not Customer) || await users.IsInRoleAsync(existing, "Admin") != admin
                || !(await users.GetClaimsAsync(existing)).Any(claim => claim.Type == Marker && claim.Value == account.Key))
                throw new InvalidOperationException("Kolizja konta ShopDemo. Sprawdź konfigurację wydzielonej bazy.");
            return existing;
        }
        User created = admin ? new User() : new Customer();
        created.UserName = userName;
        created.Email = account.Email;
        created.FirstName = account.FirstName;
        created.LastName = account.LastName;
        created.RegistrationDate = now;
        Require(await users.CreateAsync(created, account.Password));
        Require(await users.AddClaimAsync(created, new Claim(Marker, account.Key)));
        if (admin) Require(await users.AddToRoleAsync(created, "Admin"));
        return created;
    }

    private static async Task AddSampleDataAsync(ApplicationDbContext db, Customer a, User b, User c, DateTime now)
    {
        var prints = new Category { Name = SeedCategory };
        var cards = new Category { Name = "Kartki z gór" };
        var supplier = new Supplier { FirstName = "Studio", LastName = "Tatry", RegistrationDate = now };
        var products = new[]
        {
            Product("Morskie Oko", "Wydruk fotograficzny A3 na matowym papierze. Spokojne popołudnie nad tatrzańskim jeziorem.", 49.90m, 8, "morskie-oko", prints, supplier),
            Product("Dolina Pięciu Stawów", "Panoramiczny wydruk A3 z widokiem na dolinę i górskie stawy.", 59.00m, 5, "przedni-staw", prints, supplier),
            Product("Giewont", "Wydruk fotograficzny A4 z widokiem na charakterystyczny tatrzański szczyt.", 39.90m, 7, "giewont", prints, supplier),
            Product("Kartka Morskie Oko", "Pocztówka 10 × 15 cm z miejscem na własne pozdrowienia.", 8.50m, 18, "morskie-oko", cards, supplier),
            Product("Kartka z doliny", "Pocztówka 10 × 15 cm z fotografią Doliny Pięciu Stawów.", 8.50m, 12, "przedni-staw", cards, supplier),
            Product("Kartka Giewont", "Pocztówka 10 × 15 cm z widokiem Giewontu.", 8.50m, 0, "giewont", cards, supplier)
        };
        var store = new StationaryStore { Name = "WebStore Warszawa" };
        db.Products.AddRange(products);
        db.Stores.Add(store);
        db.Addresses.AddRange(
            new Address { Customer = a, Street = "Przykładowa", BuildingNumber = "12A", City = "Warszawa", PostalCode = "00-001", Country = "Polska" },
            new Address { StationaryStore = store, Street = "Pracowni", BuildingNumber = "4", City = "Warszawa", PostalCode = "00-001", Country = "Polska" });
        db.ChatGroups.AddRange(
            new ChatGroup { Name = "Lab5 · A i B", Members = [new ChatGroupMember { UserId = a.Id }, new ChatGroupMember { UserId = b.Id }] },
            new ChatGroup { Name = "Lab5 · B i C", Members = [new ChatGroupMember { UserId = b.Id }, new ChatGroupMember { UserId = c.Id }] });
        var order = new Order
        {
            Customer = a, Status = OrderStatus.Shipped, CheckoutKey = Guid.NewGuid(), TrackingNumber = 23001, OrderDate = now.AddDays(-3),
            DeliveryDate = now, TotalAmount = products[0].Price,
            Delivery = new OrderDelivery { Street = "Przykładowa", BuildingNumber = "12A", PostalCode = "00-001", City = "Warszawa" },
            OrderProducts = [new OrderProduct { Product = products[0], ProductName = products[0].Name, Quantity = 1, UnitPrice = products[0].Price }]
        };
        db.Invoices.Add(new Invoice { Number = "DEMO/01", IssueDate = now, TotalAmount = order.TotalAmount, Orders = [order] });
        await db.SaveChangesAsync();
    }

    private static Product Product(string name, string description, decimal price, int stock, string image, Category category, Supplier supplier)
    {
        using var stream = typeof(ShopDemoData).Assembly.GetManifestResourceStream($"WebStore.Demo.{image}.jpg")
            ?? throw new InvalidOperationException("Brakuje zdjęcia produktu demonstracyjnego.");
        using var bytes = new MemoryStream();
        stream.CopyTo(bytes);
        return new Product { Name = name, Description = description, Price = price, Weight = .1f, ImageBytes = bytes.ToArray(),
            Category = category, Supplier = supplier, Stocks = [new ProductStock { Quantity = stock }] };
    }

    private static DemoAccount ReadAccount(IConfiguration settings, string key, string firstName, string lastName)
    {
        var email = settings[$"ShopDemo:{key}:Email"]?.Trim() ?? "";
        var password = settings[$"ShopDemo:{key}:Password"] ?? "";
        if (email.Length is < 6 or > 50 || !new EmailAddressAttribute().IsValid(email) || password.Length is < 6 or > 100)
            throw new InvalidOperationException($"Uzupełnij ShopDemo:{key}:Email i Password.");
        return new DemoAccount(key, firstName, lastName, email, password);
    }

    private static void Require(IdentityResult result)
    {
        if (!result.Succeeded) throw new InvalidOperationException("Sprawdź adresy i wymagania hasła kont demonstracyjnych.");
    }

    private sealed record DemoAccount(string Key, string FirstName, string LastName, string Email, string Password);
}
