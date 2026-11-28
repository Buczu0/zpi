using System.ComponentModel.DataAnnotations;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using WebStore.Services.Interfaces;
using WebStore.ViewModels.VM;

namespace WebStore.Web.Controllers;

public sealed class StoreApiController(ILogger<StoreApiController> logger, IMapper mapper, IStoreService service)
    : BaseApiController(logger, mapper)
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<StoreVm>), 200)]
    public ActionResult<IReadOnlyList<StoreVm>> Get() => Ok(service.GetStores());

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(StoreVm), 200)]
    public ActionResult<StoreVm> GetById([Range(1, int.MaxValue)] int id)
        => Ok(service.GetStore(x => x.Id == id) ?? throw new KeyNotFoundException("Nie znaleziono rekordu."));

    [HttpPost]
    [ProducesResponseType(typeof(StoreVm), 201)]
    public ActionResult<StoreVm> Post([FromBody] AddOrUpdateStoreVm model)
    {
        RequireCreateId(model.Id);
        var result = service.AddOrUpdateStore(model);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    public IActionResult Delete([Range(1, int.MaxValue)] int id)
    {
        service.DeleteStore(id);
        return NoContent();
    }

    [HttpPut]
    [ProducesResponseType(typeof(StoreVm), 200)]
    public ActionResult<StoreVm> Put([FromBody] AddOrUpdateStoreVm model)
    {
        RequireUpdateId(model.Id);
        return Ok(service.AddOrUpdateStore(model));
    }

    [HttpPut("{storeId:int}/employees/{employeeId:int}")]
    [ProducesResponseType(204)]
    public IActionResult AssignEmployee([Range(1, int.MaxValue)] int storeId, [Range(1, int.MaxValue)] int employeeId)
    {
        service.AssignEmployee(employeeId, storeId);
        return NoContent();
    }
}
