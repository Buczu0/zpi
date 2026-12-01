using AutoMapper;
using System.ComponentModel.DataAnnotations;
using System.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WebStore.DAL.EF;
using WebStore.Model.DataModels;
using WebStore.Services.Interfaces;
using WebStore.ViewModels.VM;
using WebStore.Web.Chat;

namespace WebStore.Web.Controllers;

public sealed class AccountApiController(ILogger<AccountApiController> logger, IMapper mapper, IAccountService account,
    UserManager<User> users, ApplicationDbContext db, TimeProvider clock)
    : BaseApiController(logger, mapper)
{
    [AllowAnonymous]
    [HttpPost("Login")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(LoginResultVm), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 401)]
    public async Task<ActionResult<LoginResultVm>> Login([FromForm] LoginUserVm model)
    {
        Response.Headers.CacheControl = "no-store";
        var result = await account.LoginAsync(model);
        return result is null
            ? Problem(statusCode: 401, title: "Niepoprawny e-mail lub hasło.")
            : Ok(result);
    }

    [AllowAnonymous]
    [HttpPost("Register")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    [ProducesResponseType(201)]
    public async Task<IActionResult> Register(RegisterCustomerRequest model, CancellationToken cancellation)
    {
        var email = model.Email.Trim();
        var key = users.NormalizeEmail(email);
        var customer = new Customer
        {
            Email = email, UserName = $"customer-{Guid.NewGuid():N}",
            FirstName = model.FirstName.Trim(), LastName = model.LastName.Trim(),
            RegistrationDate = clock.GetUtcNow().UtcDateTime
        };
        await using var transaction = db.Database.IsRelational()
            ? await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellation) : null;
        try
        {
            if (await users.Users.AnyAsync(user => user.NormalizedEmail == key, cancellation))
                throw new InvalidOperationException("Istnieje już konto z tym adresem e-mail.");
            var result = await users.CreateAsync(customer, model.Password);
            if (result.Errors.Any(error => error.Code == nameof(IdentityErrorDescriber.DuplicateEmail)))
                throw new InvalidOperationException("Istnieje już konto z tym adresem e-mail.");
            if (result.Errors.Any(error => error.Code == nameof(IdentityErrorDescriber.DuplicateUserName)))
                throw new InvalidOperationException("Rejestracja koliduje z innym zapisem. Spróbuj ponownie.");
            if (result.Errors.Any(error => error.Code.StartsWith("Password", StringComparison.Ordinal)))
                throw new ArgumentException("Hasło musi mieć co najmniej 6 znaków, małą i wielką literę, cyfrę i znak specjalny.");
            if (!result.Succeeded)
                throw new ArgumentException("Sprawdź dane rejestracji i spróbuj ponownie.");
            if (transaction is not null) await transaction.CommitAsync(cancellation);
            return StatusCode(201);
        }
        catch (Exception error) when ((error as SqlException ?? error.InnerException as SqlException)?.Number is 2601 or 2627 or 1205)
        {
            throw new InvalidOperationException("Rejestracja koliduje z równoczesnym zapisem. Spróbuj się zalogować lub ponów rejestrację.", error);
        }
    }
}

public sealed class RegisterCustomerRequest
{
    [Required, StringLength(80)]
    public string FirstName { get; set; } = "";
    [Required, StringLength(80)]
    public string LastName { get; set; } = "";
    private string email = "";
    [Required, EmailAddress, StringLength(50, MinimumLength = 6)]
    public string Email { get => email; set => email = value?.Trim() ?? ""; }
    [Required, StringLength(100, MinimumLength = 6), DataType(DataType.Password)]
    public string Password { get; set; } = "";
}

[ApiController]
[Authorize]
[Route("api/session")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class SessionController(ApplicationDbContext db, TimeProvider clock) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<SessionProfile>> Get(CancellationToken cancellation)
    {
        var id = ChatUserIdProvider.ReadId(User);
        var now = clock.GetUtcNow();
        var account = await db.Users.Where(user => user.Id == id && user.PasswordHash != null
            && (!user.LockoutEnabled || user.LockoutEnd == null || user.LockoutEnd <= now))
            .Select(user => new { user.FirstName, user.LastName, IsCustomer = user is Customer })
            .SingleOrDefaultAsync(cancellation);
        if (account is null) return Unauthorized();
        return Ok(new SessionProfile(account.FirstName, account.LastName, account.IsCustomer, User.IsInRole("Admin")));
    }
}

public sealed record SessionProfile(string FirstName, string LastName, bool IsCustomer, bool IsAdmin);
