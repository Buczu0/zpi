using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WebStore.DAL.EF;
using WebStore.Model.DataModels;
using WebStore.Services.Interfaces;
using WebStore.Services.Validation;
using WebStore.ViewModels.VM;

namespace WebStore.Services.ConcreteServices;

public class OrderService(ApplicationDbContext db, IMapper mapper, ILogger<OrderService> logger, TimeProvider clock)
    : BaseService(db, mapper, logger), IOrderService
{
    private IQueryable<Order> Query => DbContext.Orders.AsNoTracking().Include(x => x.OrderProducts);
    private static readonly TimeZoneInfo Warsaw = TimeZoneInfo.FindSystemTimeZoneById("Europe/Warsaw");

    public OrderVm AddOrUpdateOrder(AddOrUpdateOrderVm model)
    {
        ArgumentNullException.ThrowIfNull(model);
        Guard.Id(model.Id);
        Guard.Utc(model.DeliveryDate, nameof(model.DeliveryDate));
        if (model.TrackingNumber < 0) throw new ArgumentException("Numer śledzenia nie może być ujemny.", nameof(model.TrackingNumber));
        if (model.Items is null || model.Items.Count == 0 || model.Items.Any(x => x is null || x.Quantity <= 0))
            throw new ArgumentException("Zamówienie wymaga pozycji z dodatnimi ilościami.", nameof(model.Items));
        if (model.Items.Select(x => x.ProductId).Distinct().Count() != model.Items.Count)
            throw new ArgumentException("Produkt może wystąpić w zamówieniu tylko raz.", nameof(model.Items));

        var entity = Write(() =>
        {
            var creating = model.Id.GetValueOrDefault() == 0;
            var order = creating
                ? new Order { OrderDate = clock.GetUtcNow().UtcDateTime, Status = OrderStatus.Placed }
                : DbContext.Orders.Include(x => x.OrderProducts).SingleOrDefault(x => x.Id == model.Id)
                    ?? throw new KeyNotFoundException("Nie znaleziono zamówienia.");
            if (order.InvoiceId.HasValue) throw new InvalidOperationException("Nie można edytować zafakturowanego zamówienia.");
            if (model.DeliveryDate < order.OrderDate)
                throw new ArgumentException("Dostawa nie może poprzedzać utworzenia zamówienia.", nameof(model.DeliveryDate));
            if (order.Status is OrderStatus.Shipped or OrderStatus.Cancelled)
                throw new InvalidOperationException("Zakończone zamówienie jest dostępne tylko do odczytu.");
            if (order.CheckoutKey.HasValue)
            {
                var saved = order.OrderProducts.ToDictionary(item => item.ProductId, item => item.Quantity);
                if (model.CustomerId != order.CustomerId || model.Items.Count != saved.Count
                    || model.Items.Any(item => saved.GetValueOrDefault(item.ProductId) != item.Quantity))
                    throw new InvalidOperationException("Dane potwierdzone przez klienta są dostępne tylko do odczytu.");
                order.DeliveryDate = model.DeliveryDate;
                order.TrackingNumber = model.TrackingNumber;
                return order;
            }
            if (!DbContext.Customers.Any(x => x.Id == model.CustomerId))
                throw new KeyNotFoundException("Nie znaleziono klienta.");
            var ids = model.Items.Select(x => x.ProductId).ToArray();
            var products = DbContext.Products.AsNoTracking().Where(x => ids.Contains(x.Id)).ToDictionary(x => x.Id);
            if (products.Count != ids.Length) throw new KeyNotFoundException("Nie znaleziono jednego z produktów.");
            var total = Guard.SumMoney(model.Items.Select(x => products[x.ProductId].Price * x.Quantity));
            if (order.Status.HasValue)
                StockLedger.ApplyOrder(DbContext, Quantities(order), model.Items.ToDictionary(item => item.ProductId, item => item.Quantity));

            // Zmiany dopiero po sprawdzeniu całego modelu.
            order.CustomerId = model.CustomerId;
            order.DeliveryDate = model.DeliveryDate;
            order.TrackingNumber = model.TrackingNumber;
            order.TotalAmount = total;
            foreach (var removed in order.OrderProducts.Where(x => !ids.Contains(x.ProductId)).ToList())
            {
                DbContext.OrderProducts.Remove(removed);
                order.OrderProducts.Remove(removed);
            }
            foreach (var item in model.Items)
            {
                var line = order.OrderProducts.SingleOrDefault(x => x.ProductId == item.ProductId);
                if (line is null)
                {
                    line = new OrderProduct { ProductId = item.ProductId };
                    order.OrderProducts.Add(line);
                }
                line.Quantity = item.Quantity;
                line.UnitPrice = products[item.ProductId].Price;
                if (order.Status.HasValue) line.ProductName = products[item.ProductId].Name;
            }
            if (creating) DbContext.Orders.Add(order);
            return order;
        });
        return Mapper.Map<OrderVm>(entity);
    }

    public OrderVm Place(int customerId, CheckoutVm model)
    {
        ArgumentNullException.ThrowIfNull(model);
        if (model.CheckoutKey == Guid.Empty) throw new ArgumentException("Brak identyfikatora zatwierdzenia.");
        if (model.Items is not { Count: > 0 }
            || model.Items.Any(item => item is null || item.ProductId <= 0 || item.Quantity <= 0 || item.ExpectedUnitPrice is null)
            || model.Items.Select(item => item.ProductId).Distinct().Count() != model.Items.Count)
            throw new ArgumentException("Koszyk wymaga różnych produktów z dodatnimi ilościami i aktualnymi cenami.");

        ArgumentNullException.ThrowIfNull(model.Address);
        var address = new ShippingAddressVm
        {
            Street = model.Address.Street?.Trim() ?? "",
            BuildingNumber = model.Address.BuildingNumber?.Trim() ?? "",
            ApartmentNumber = string.IsNullOrWhiteSpace(model.Address.ApartmentNumber) ? null : model.Address.ApartmentNumber.Trim(),
            PostalCode = model.Address.PostalCode?.Trim() ?? "",
            City = model.Address.City?.Trim() ?? ""
        };
        if (!Validator.TryValidateObject(address, new ValidationContext(address), [], validateAllProperties: true))
            throw new ArgumentException("Uzupełnij polski adres dostawy z kodem w formacie 00-000.");
        var order = Write(() =>
        {
            if (!DbContext.Customers.Any(customer => customer.Id == customerId))
                throw new KeyNotFoundException("Nie znaleziono klienta.");
            var existing = DbContext.Orders.Include(entry => entry.OrderProducts)
                .SingleOrDefault(entry => entry.CustomerId == customerId && entry.CheckoutKey == model.CheckoutKey);
            if (existing is not null) return RequireSameCheckout(existing, address, model.Items);

            var quantities = model.Items.ToDictionary(item => item.ProductId, item => item.Quantity);
            var ids = quantities.Keys.ToArray();
            var products = DbContext.Products.AsNoTracking().Where(product => ids.Contains(product.Id))
                .Select(product => new { product.Id, product.Name, product.Price }).ToDictionary(product => product.Id);
            if (products.Count != ids.Length || model.Items.Any(item => products[item.ProductId].Price != item.ExpectedUnitPrice))
                throw new InvalidOperationException("Cena lub dostępność się zmieniła. Sprawdź aktualne podsumowanie.");
            var now = clock.GetUtcNow().UtcDateTime;
            var deliveryDate = TimeZoneInfo.ConvertTimeToUtc(
                TimeZoneInfo.ConvertTimeFromUtc(now, Warsaw).Date.AddDays(3).AddHours(12), Warsaw);
            var created = new Order
            {
                CustomerId = customerId, CheckoutKey = model.CheckoutKey, Status = OrderStatus.Placed,
                OrderDate = now, DeliveryDate = deliveryDate,
                TotalAmount = Guard.SumMoney(model.Items.Select(item => products[item.ProductId].Price * item.Quantity)),
                Delivery = new OrderDelivery
                {
                    Street = address.Street, BuildingNumber = address.BuildingNumber, ApartmentNumber = address.ApartmentNumber,
                    PostalCode = address.PostalCode, City = address.City
                },
                OrderProducts = model.Items.Select(item => new OrderProduct
                {
                    ProductId = item.ProductId, ProductName = products[item.ProductId].Name,
                    Quantity = item.Quantity, UnitPrice = products[item.ProductId].Price
                }).ToList()
            };
            StockLedger.ApplyOrder(DbContext, new Dictionary<int, int>(), quantities);
            DbContext.Orders.Add(created);
            return created;
        });
        return Mapper.Map<OrderVm>(order);
    }

    private static Order RequireSameCheckout(Order existing, ShippingAddressVm address, IReadOnlyList<CheckoutLineVm> items)
    {
        var saved = existing.Delivery!;
        var lines = existing.OrderProducts.ToDictionary(line => line.ProductId);
        if (saved.Street != address.Street || saved.BuildingNumber != address.BuildingNumber
            || saved.ApartmentNumber != address.ApartmentNumber || saved.PostalCode != address.PostalCode || saved.City != address.City
            || lines.Count != items.Count || items.Any(item => !lines.TryGetValue(item.ProductId, out var line)
                || line.Quantity != item.Quantity || line.UnitPrice != item.ExpectedUnitPrice))
            throw new InvalidOperationException("Identyfikator zatwierdzenia dotyczy innego zamówienia.");
        return existing;
    }

    public OrderVm ChangeStatus(int id, OrderStatus status)
    {
        var order = Write(() =>
        {
            var saved = DbContext.Orders.Include(entry => entry.OrderProducts).SingleOrDefault(entry => entry.Id == id)
                ?? throw new KeyNotFoundException("Nie znaleziono zamówienia.");
            if (saved.Status == status) return saved;
            var allowed = (saved.Status, status) switch
            {
                (OrderStatus.Placed, OrderStatus.Processing or OrderStatus.Cancelled) => true,
                (OrderStatus.Processing, OrderStatus.Shipped or OrderStatus.Cancelled) => true,
                _ => false
            };
            if (!allowed) throw new InvalidOperationException("Ta zmiana statusu jest niedozwolona.");
            if (status == OrderStatus.Cancelled)
                StockLedger.ApplyOrder(DbContext, Quantities(saved), new Dictionary<int, int>());
            saved.Status = status;
            return saved;
        });
        return Mapper.Map<OrderVm>(order);
    }

    private static Dictionary<int, int> Quantities(Order order)
        => order.OrderProducts.ToDictionary(line => line.ProductId, line => line.Quantity);

    public void DeleteOrder(int id)
    {
        if (id <= 0) throw new ArgumentException("Id musi być dodatnie.", nameof(id));
        Write(() =>
        {
            var order = DbContext.Orders.Include(x => x.OrderProducts).SingleOrDefault(x => x.Id == id)
                ?? throw new KeyNotFoundException("Nie znaleziono zamówienia.");
            if (order.Status.HasValue)
                throw new InvalidOperationException("Zamówienia z historią statusów można anulować przed wysyłką.");
            if (order.InvoiceId.HasValue)
                throw new InvalidOperationException("Nie można usunąć zafakturowanego zamówienia.");
            DbContext.OrderProducts.RemoveRange(order.OrderProducts);
            DbContext.Orders.Remove(order);
            return order;
        });
    }

    public OrderVm? GetOrder(Expression<Func<Order, bool>> filter) => ReadOne<Order, OrderVm>(Query, filter);
    public IReadOnlyList<OrderVm> GetOrders(Expression<Func<Order, bool>>? filter = null) => ReadMany<Order, OrderVm>(Query, filter);
}
