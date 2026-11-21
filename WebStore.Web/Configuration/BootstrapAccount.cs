using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebStore.DAL.EF;
using WebStore.Model.DataModels;

namespace WebStore.Web.Configuration;

public sealed class BootstrapAccount(ApplicationDbContext db, UserManager<User> users,
    RoleManager<IdentityRole<int>> roles, IConfiguration config, IHostEnvironment environment, TimeProvider clock)
{
    private const string Marker = "webstore:bootstrap";

    public async Task RunAsync()
    {
        if (!config.GetValue<bool>("Bootstrap:Enabled")) return;
        if (!environment.IsDevelopment())
            throw new InvalidOperationException("Przygotowanie konta Bootstrap jest dozwolone wyłącznie w Development.");
        var email = config["Bootstrap:Email"]?.Trim() ?? "";
        var password = config["Bootstrap:Password"] ?? "";
        var firstName = config["Bootstrap:FirstName"]?.Trim() ?? "";
        var lastName = config["Bootstrap:LastName"]?.Trim() ?? "";
        if (email.Length is < 6 or > 50 || !new EmailAddressAttribute().IsValid(email)
            || password.Length is < 6 or > 100 || firstName.Length == 0 || lastName.Length == 0)
            throw new InvalidOperationException("Uzupełnij poprawne ustawienia Bootstrap: Email, Password, FirstName, LastName.");

        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var normalized = users.NormalizeEmail(email);
        var name = users.NormalizeName(email);
        var existing = await db.Users.Where(x => x.NormalizedEmail == normalized || x.NormalizedUserName == name).ToListAsync();
        if (existing.Count != 0)
        {
            if (existing.Count != 1 || existing[0].GetType() != typeof(User)
                || existing[0].NormalizedEmail != normalized || existing[0].NormalizedUserName != name
                || !(await users.GetClaimsAsync(existing[0])).Any(x => x.Type == Marker && x.Value == "1")
                || !await users.IsInRoleAsync(existing[0], "Admin"))
                throw new InvalidOperationException("Kolizja konta Bootstrap. Istniejące konto pozostawiono bez zmian.");
            await transaction.CommitAsync();
            return;
        }
        if (!await roles.RoleExistsAsync("Admin")) Ensure(await roles.CreateAsync(new("Admin")));
        var user = new User
        {
            UserName = email, Email = email, FirstName = firstName, LastName = lastName,
            RegistrationDate = clock.GetUtcNow().UtcDateTime
        };
        Ensure(await users.CreateAsync(user, password));
        Ensure(await users.AddToRoleAsync(user, "Admin"));
        Ensure(await users.AddClaimAsync(user, new Claim(Marker, "1")));
        await transaction.CommitAsync();
    }

    private static void Ensure(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException("Nie udało się przygotować konta Bootstrap. Sprawdź unikalność konta i politykę hasła Identity.");
    }
}
