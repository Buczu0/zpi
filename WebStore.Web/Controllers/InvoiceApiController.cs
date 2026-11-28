using System.ComponentModel.DataAnnotations;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using WebStore.Services.Interfaces;
using WebStore.ViewModels.VM;

namespace WebStore.Web.Controllers;

public sealed class InvoiceApiController(ILogger<InvoiceApiController> logger, IMapper mapper, IInvoiceService service)
    : BaseApiController(logger, mapper)
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<InvoiceVm>), 200)]
    public ActionResult<IReadOnlyList<InvoiceVm>> Get() => Ok(service.GetInvoices(x => !x.IsArchived));

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(InvoiceVm), 200)]
    public ActionResult<InvoiceVm> GetById([Range(1, int.MaxValue)] int id)
        => Ok(service.GetInvoice(x => x.Id == id) ?? throw new KeyNotFoundException("Nie znaleziono rekordu."));

    [HttpPost]
    [ProducesResponseType(typeof(InvoiceVm), 201)]
    public ActionResult<InvoiceVm> Post([FromBody] AddOrUpdateInvoiceVm model)
    {
        RequireCreateId(model.Id);
        var result = service.AddOrUpdateInvoice(model);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    public IActionResult Delete([Range(1, int.MaxValue)] int id)
    {
        service.ArchiveInvoice(id);
        return NoContent();
    }

    [HttpPut]
    [ProducesResponseType(typeof(InvoiceVm), 200)]
    public ActionResult<InvoiceVm> Put([FromBody] AddOrUpdateInvoiceVm model)
    {
        RequireUpdateId(model.Id);
        return Ok(service.AddOrUpdateInvoice(model));
    }
}
