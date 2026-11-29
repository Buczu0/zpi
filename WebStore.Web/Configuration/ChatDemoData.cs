using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WebStore.DAL.EF;
using WebStore.Model.DataModels;

namespace WebStore.Web.Configuration;

internal static class ChatDemoData
{
    private const string DatabaseName = "WebStoreLab5Demo";
    private const string Marker = "webstore:lab5-demo";

    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration, IHostEnvironment environment)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        var connection = new SqlConnectionStringBuilder(db.Database.GetConnectionString());
        var catalog = connection.InitialCatalog;
        var dedicated = catalog.Equals(DatabaseName, StringComparison.OrdinalIgnoreCase)
            || (catalog.StartsWith(DatabaseName + "_", StringComparison.OrdinalIgnoreCase)
                && catalog.Length > DatabaseName.Length + 1
                && catalog[(DatabaseName.Length + 1)..].All(char.IsAsciiLetterOrDigit));
        if (!environment.IsDevelopment()
            || !dedicated
            || !string.IsNullOrEmpty(connection.AttachDBFilename)
            || configuration.GetValue<bool>("Bootstrap:Enabled") || configuration.GetValue<bool>("DemoData:Enabled"))
            throw new InvalidOperationException($"Lab5Demo wymaga Development, osobnej bazy {DatabaseName} i wyłączonych Bootstrap oraz DemoData.");

        var accounts = new[] { ("A", "Alicja"), ("B", "Bartek"), ("C", "Celina") }.Select(demo =>
        {
            var email = configuration[$"Lab5Demo:{demo.Item1}:Email"]?.Trim() ?? "";
            var password = configuration[$"Lab5Demo:{demo.Item1}:Password"] ?? "";
            if (email.Length is < 6 or > 50 || !new EmailAddressAttribute().IsValid(email)
                || password.Length is < 6 or > 100)
                throw new InvalidOperationException($"Uzupełnij Lab5Demo:{demo.Item1}:Email i Password.");
            return (Code: demo.Item1, FirstName: demo.Item2, Email: email, Password: password);
        }).ToArray();
        if (accounts.Select(account => account.Email).Distinct(StringComparer.OrdinalIgnoreCase).Count() != accounts.Length)
            throw new InvalidOperationException("Konta demonstracyjne wymagają różnych adresów e-mail.");

        await db.Database.MigrateAsync();
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var users = services.GetRequiredService<UserManager<User>>();
        var clock = services.GetRequiredService<TimeProvider>();
        var ids = new Dictionary<string, int>();
        foreach (var account in accounts)
        {
            var userName = "webstore-lab5-demo-" + account.Code;
            var normalizedName = users.NormalizeName(userName);
            var normalizedEmail = users.NormalizeEmail(account.Email);
            var collisions = await db.Users.Where(user => user.NormalizedUserName == normalizedName
                || user.NormalizedEmail == normalizedEmail).ToListAsync();
            User user;
            if (collisions.Count == 0)
            {
                user = new User
                {
                    UserName = userName, Email = account.Email, FirstName = account.FirstName, LastName = "Demo",
                    RegistrationDate = clock.GetUtcNow().UtcDateTime
                };
                Ensure(await users.CreateAsync(user, account.Password));
                Ensure(await users.AddClaimAsync(user, new Claim(Marker, account.Code)));
            }
            else
            {
                user = collisions[0];
                if (collisions.Count != 1 || user.NormalizedUserName != normalizedName || user.NormalizedEmail != normalizedEmail
                    || !(await users.GetClaimsAsync(user)).Any(claim => claim.Type == Marker && claim.Value == account.Code))
                    throw new InvalidOperationException($"Kolizja konta demonstracyjnego {account.Code}.");
            }
            ids.Add(account.Code, user.Id);
        }

        await EnsureGroupAsync(db, "Lab5 · A i B", ids["A"], ids["B"]);
        await EnsureGroupAsync(db, "Lab5 · B i C", ids["B"], ids["C"]);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    private static async Task EnsureGroupAsync(ApplicationDbContext db, string name, int first, int second)
    {
        var group = await db.ChatGroups.Include(item => item.Members).SingleOrDefaultAsync(item => item.Name == name);
        if (group is null) db.ChatGroups.Add(group = new ChatGroup { Name = name });
        foreach (var userId in new[] { first, second })
            if (!group.Members.Any(member => member.UserId == userId))
                group.Members.Add(new ChatGroupMember { UserId = userId });
    }

    private static void Ensure(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException("Nie udało się przygotować kont Lab5. Sprawdź dane i politykę hasła Identity.");
    }
}
