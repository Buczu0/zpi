using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebStore.Web.Controllers;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/[controller]")]
[ProducesResponseType(typeof(ProblemDetails), 400)]
[ProducesResponseType(typeof(ProblemDetails), 404)]
[ProducesResponseType(typeof(ProblemDetails), 409)]
[ProducesResponseType(typeof(ProblemDetails), 500)]
public abstract class BaseApiController(ILogger logger, IMapper mapper) : ControllerBase
{
    protected readonly ILogger Logger = logger;
    protected readonly IMapper Mapper = mapper;

    protected static void RequireCreateId(int? id)
    {
        if (id is not null and not 0) throw new ArgumentException("POST wymaga Id równego null lub 0.");
    }

    protected static void RequireUpdateId(int? id)
    {
        if (id.GetValueOrDefault() <= 0) throw new ArgumentException("PUT wymaga dodatniego Id.");
    }
}
