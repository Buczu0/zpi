using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebStore.Web.Chat;

namespace WebStore.Web.Controllers;

[ApiController]
[Authorize]
public sealed class ChatController(ChatAudience audience) : ControllerBase
{
    [HttpGet(ChatHub.DirectoryPath)]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<ActionResult<ChatDirectory>> Recipients(CancellationToken cancellation)
    {
        var directory = await audience.DirectoryAsync(ChatUserIdProvider.ReadId(User), cancellation);
        if (directory is null) return Unauthorized();
        return Ok(directory);
    }
}
