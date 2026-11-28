using System.Linq.Expressions;
using WebStore.Model.DataModels;
using WebStore.ViewModels.VM;

namespace WebStore.Services.Interfaces;

public interface IOrderService
{
    OrderVm AddOrUpdateOrder(AddOrUpdateOrderVm model);
    void DeleteOrder(int id);
    OrderVm? GetOrder(Expression<Func<Order, bool>> filter);
    IReadOnlyList<OrderVm> GetOrders(Expression<Func<Order, bool>>? filter = null);
}
