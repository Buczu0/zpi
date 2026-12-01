using System.ComponentModel.DataAnnotations;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using WebStore.Services.Interfaces;
using WebStore.ViewModels.VM;
using WebStore.Web.Api;

namespace WebStore.Web.Controllers;

public sealed class ProductApiController(ILogger<ProductApiController> logger, IMapper mapper, IProductService service)
    : BaseApiController(logger, mapper)
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ProductVm>), 200)]
    public ActionResult<IReadOnlyList<ProductVm>> Get() => Ok(service.GetProducts());

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductVm), 200)]
    public ActionResult<ProductVm> GetById([Range(1, int.MaxValue)] int id)
        => Ok(service.GetProduct(x => x.Id == id) ?? throw new KeyNotFoundException("Nie znaleziono rekordu."));

    [HttpPost]
    [ProducesResponseType(typeof(ProductVm), 201)]
    public ActionResult<ProductVm> Post([FromBody] ProductWriteRequest request)
    {
        RequireCreateId(request.Id);
        var result = service.AddOrUpdateProduct(request.ToServiceModel(request.ImageBytes));
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut]
    [ProducesResponseType(typeof(ProductVm), 200)]
    public ActionResult<ProductVm> Put([FromBody] ProductUpdateRequest request)
    {
        RequireUpdateId(request.Id);
        var result = request.ImageBytes is { } image
            ? service.AddOrUpdateProduct(request.ToServiceModel(image))
            : service.UpdateProductDetails(request.ToServiceModel([]));
        return Ok(result);
    }

    [HttpPut("{id:int}/stock")]
    [ProducesResponseType(typeof(ProductVm), 200)]
    public ActionResult<ProductVm> Stock([Range(1, int.MaxValue)] int id, StockRequest request)
        => Ok(service.SetStock(id, request.Quantity));

    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    public IActionResult Delete([Range(1, int.MaxValue)] int id)
    {
        service.DeleteProduct(id);
        return NoContent();
    }
}

public sealed class StockRequest
{
    [Newtonsoft.Json.JsonRequired]
    [Range(0, int.MaxValue)]
    public int Quantity { get; set; }
}
