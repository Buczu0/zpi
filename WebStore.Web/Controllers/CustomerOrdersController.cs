using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebStore.DAL.EF;
using WebStore.Services.Interfaces;
using WebStore.ViewModels.VM;
using WebStore.Web.Chat;

namespace WebStore.Web.Controllers;

[ApiController]
[Authorize]
[Route("api/shop/orders")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class CustomerOrdersController(ApplicationDbContext db, IOrderService service, IInvoiceService invoices, TimeProvider clock)
    : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OrderVm>>> List(CancellationToken cancellation)
    {
        var id = await CurrentCustomerAsync(cancellation);
        if (id is null) return Forbid();
        return Ok(service.GetOrders(order => order.CustomerId == id)
            .OrderByDescending(order => order.OrderDate).ThenByDescending(order => order.Id));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderVm>> Get([Range(1, int.MaxValue)] int id, CancellationToken cancellation)
    {
        var customer = await CurrentCustomerAsync(cancellation);
        if (customer is null) return Forbid();
        return Ok(service.GetOrder(order => order.Id == id && order.CustomerId == customer)
            ?? throw new KeyNotFoundException("Nie znaleziono zamówienia."));
    }

    [HttpPost]
    public async Task<ActionResult<OrderVm>> Place(CheckoutVm request, CancellationToken cancellation)
    {
        var customer = await CurrentCustomerAsync(cancellation);
        if (customer is null) return Forbid();
        var result = service.Place(customer.Value, request);
        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
    }

    [HttpGet("checkout/{key:guid}")]
    public async Task<ActionResult<OrderVm>> FindCheckout(Guid key, CancellationToken cancellation)
    {
        var customer = await CurrentCustomerAsync(cancellation);
        if (customer is null) return Forbid();
        return Ok(service.GetOrder(order => order.CheckoutKey == key && order.CustomerId == customer)
            ?? throw new KeyNotFoundException("Nie znaleziono zamówienia dla tego potwierdzenia."));
    }

    [HttpGet("invoices/{id:int}")]
    public async Task<ActionResult<InvoiceVm>> Invoice([Range(1, int.MaxValue)] int id, CancellationToken cancellation)
    {
        var customer = await CurrentCustomerAsync(cancellation);
        if (customer is null) return Forbid();
        return Ok(invoices.GetInvoice(invoice => invoice.Id == id && invoice.Orders.Any()
                && invoice.Orders.All(order => order.CustomerId == customer))
            ?? throw new KeyNotFoundException("Nie znaleziono faktury."));
    }

    private async Task<int?> CurrentCustomerAsync(CancellationToken cancellation)
    {
        var id = ChatUserIdProvider.ReadId(User);
        var now = clock.GetUtcNow();
        return await db.Customers.AnyAsync(customer => customer.Id == id && customer.PasswordHash != null
            && (!customer.LockoutEnabled || customer.LockoutEnd == null || customer.LockoutEnd <= now), cancellation)
            ? id : null;
    }
}
