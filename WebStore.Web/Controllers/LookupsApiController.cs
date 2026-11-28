using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebStore.DAL.EF;
using WebStore.ViewModels.VM;

namespace WebStore.Web.Controllers;

public sealed class LookupsApiController(ILogger<LookupsApiController> logger, IMapper mapper, ApplicationDbContext db)
    : BaseApiController(logger, mapper)
{
    [HttpGet]
    public async Task<ActionResult<LookupsVm>> Get(CancellationToken cancellationToken)
    {
        var categories = await db.Categories.OrderBy(x => x.Name).ThenBy(x => x.Id)
            .Select(x => new LookupOptionVm(x.Id, x.Name)).ToListAsync(cancellationToken);
        var suppliers = await db.Suppliers.OrderBy(x => x.LastName).ThenBy(x => x.FirstName).ThenBy(x => x.Id)
            .Select(x => new LookupOptionVm(x.Id, x.FirstName + " " + x.LastName)).ToListAsync(cancellationToken);
        var customers = await db.Customers.OrderBy(x => x.LastName).ThenBy(x => x.FirstName).ThenBy(x => x.Id)
            .Select(x => new LookupOptionVm(x.Id, x.FirstName + " " + x.LastName)).ToListAsync(cancellationToken);
        return Ok(new LookupsVm(categories, suppliers, customers));
    }
}
