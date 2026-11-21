using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebStore.Services.Interfaces;
using WebStore.ViewModels.VM;

namespace WebStore.Web.Controllers;

public sealed class AccountApiController(ILogger<AccountApiController> logger, IMapper mapper, IAccountService account)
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
}
