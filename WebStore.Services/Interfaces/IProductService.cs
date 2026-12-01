using System.Linq.Expressions;
using WebStore.Model.DataModels;
using WebStore.ViewModels.VM;

namespace WebStore.Services.Interfaces;

public interface IProductService
{
    ProductVm AddOrUpdateProduct(AddOrUpdateProductVm model);
    ProductVm UpdateProductDetails(AddOrUpdateProductVm model);
    ProductVm SetStock(int id, int quantity);
    void DeleteProduct(int id);
    ProductVm? GetProduct(Expression<Func<Product, bool>> filter);
    IReadOnlyList<ProductVm> GetProducts(Expression<Func<Product, bool>>? filter = null);
}
