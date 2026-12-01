using System.Linq.Expressions;
using WebStore.Model.DataModels;
using WebStore.ViewModels.VM;

namespace WebStore.Services.Interfaces;

public interface IOrderService
{
    OrderVm AddOrUpdateOrder(AddOrUpdateOrderVm model);
    OrderVm Place(int customerId, CheckoutVm model);
    OrderVm ChangeStatus(int id, OrderStatus status);
    void DeleteOrder(int id);
    OrderVm? GetOrder(Expression<Func<Order, bool>> filter);
    IReadOnlyList<OrderVm> GetOrders(Expression<Func<Order, bool>>? filter = null);
}
