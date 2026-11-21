using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using WebStore.Model.DataModels;
using WebStore.Services.Interfaces;
using WebStore.ViewModels.VM;

namespace WebStore.Services.ConcreteServices;

public sealed class AccountService(UserManager<User> users, IOptions<JwtOptionsVm> options, TimeProvider clock)
    : IAccountService
{
    public async Task<LoginResultVm?> LoginAsync(LoginUserVm model)
    {
        ArgumentNullException.ThrowIfNull(model);
        if (!Validator.TryValidateObject(model, new ValidationContext(model), [], true))
            throw new ArgumentException("Niepoprawne dane formularza logowania.");
        var email = users.NormalizeEmail(model.Login);
        // Model Lab1 dopuszcza powtórzone e-maile; nie wybieramy arbitralnie jednego konta.
        var candidates = await users.Users.Where(x => x.NormalizedEmail == email).Take(2).ToListAsync();
        if (candidates.Count != 1) return null;
        var user = candidates[0];
        if ((users.SupportsUserLockout && await users.IsLockedOutAsync(user))
            || !await users.CheckPasswordAsync(user, model.Password)) return null;

        var now = clock.GetUtcNow().UtcDateTime;
        var settings = options.Value;
        var expires = now.AddMinutes(settings.TokenExpirationMinutes);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString(CultureInfo.InvariantCulture)),
            new(JwtRegisteredClaimNames.Email, user.Email!),
            new("name", user.Email!),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N")),
            new(JwtRegisteredClaimNames.Iat, new DateTimeOffset(now).ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture), ClaimValueTypes.Integer64)
        };
        claims.AddRange((await users.GetRolesAsync(user)).Select(role => new Claim("role", role)));
        var token = new JwtSecurityToken(settings.Issuer, settings.Audience, claims, now, expires,
            new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.SecretKey)), SecurityAlgorithms.HmacSha256));
        return new(new JwtSecurityTokenHandler().WriteToken(token), expires.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture));
    }
}
