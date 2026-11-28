using System.ComponentModel.DataAnnotations;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using WebStore.Services.Interfaces;
using WebStore.ViewModels.VM;

namespace WebStore.Web.Controllers;

public sealed class OrderApiController(ILogger<OrderApiController> logger, IMapper mapper, IOrderService service)
    : BaseApiController(logger, mapper)
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<OrderVm>), 200)]
    public ActionResult<IReadOnlyList<OrderVm>> Get() => Ok(service.GetOrders());

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(OrderVm), 200)]
    public ActionResult<OrderVm> GetById([Range(1, int.MaxValue)] int id)
        => Ok(service.GetOrder(x => x.Id == id) ?? throw new KeyNotFoundException("Nie znaleziono rekordu."));

    [HttpPost]
    [ProducesResponseType(typeof(OrderVm), 201)]
    public ActionResult<OrderVm> Post([FromBody] AddOrUpdateOrderVm model)
    {
        RequireCreateId(model.Id);
        var result = service.AddOrUpdateOrder(model);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    public IActionResult Delete([Range(1, int.MaxValue)] int id)
    {
        service.DeleteOrder(id);
        return NoContent();
    }

    [HttpPut]
    [ProducesResponseType(typeof(OrderVm), 200)]
    public ActionResult<OrderVm> Put([FromBody] AddOrUpdateOrderVm model)
    {
        RequireUpdateId(model.Id);
        return Ok(service.AddOrUpdateOrder(model));
    }
}
