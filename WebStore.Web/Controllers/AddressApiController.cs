using System.ComponentModel.DataAnnotations;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using WebStore.Services.Interfaces;
using WebStore.ViewModels.VM;

namespace WebStore.Web.Controllers;

public sealed class AddressApiController(ILogger<AddressApiController> logger, IMapper mapper, IAddressService service)
    : BaseApiController(logger, mapper)
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AddressVm>), 200)]
    public ActionResult<IReadOnlyList<AddressVm>> Get() => Ok(service.GetAddresses());

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(AddressVm), 200)]
    public ActionResult<AddressVm> GetById([Range(1, int.MaxValue)] int id)
        => Ok(service.GetAddress(x => x.Id == id) ?? throw new KeyNotFoundException("Nie znaleziono rekordu."));

    [HttpPost]
    [ProducesResponseType(typeof(AddressVm), 201)]
    public ActionResult<AddressVm> Post([FromBody] AddOrUpdateAddressVm model)
    {
        RequireCreateId(model.Id);
        var result = service.AddOrUpdateAddress(model);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    public IActionResult Delete([Range(1, int.MaxValue)] int id)
    {
        service.DeleteAddress(id);
        return NoContent();
    }

    [HttpPut]
    [ProducesResponseType(typeof(AddressVm), 200)]
    public ActionResult<AddressVm> Put([FromBody] AddOrUpdateAddressVm model)
    {
        RequireUpdateId(model.Id);
        return Ok(service.AddOrUpdateAddress(model));
    }

    [HttpPut("customer/{customerId:int}/defaults")]
    [ProducesResponseType(typeof(CustomerAddressesVm), 200)]
    public ActionResult<CustomerAddressesVm> SetDefaults([Range(1, int.MaxValue)] int customerId, [FromBody] SetCustomerAddressesVm model)
        => Ok(service.SetCustomerAddresses(customerId, model.BillingAddressId, model.ShippingAddressId));
}
