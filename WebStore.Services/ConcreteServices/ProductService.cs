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

public class ProductService(ApplicationDbContext db, IMapper mapper, ILogger<ProductService> logger)
    : BaseService(db, mapper, logger), IProductService
{
    private IQueryable<Product> Query => DbContext.Products.AsNoTracking().Include(x => x.Stocks);

    public void DeleteProduct(int id)
    {
        if (id <= 0) throw new ArgumentException("Id musi być dodatnie.", nameof(id));
        Write(() =>
        {
            var product = DbContext.Products.SingleOrDefault(x => x.Id == id)
                ?? throw new KeyNotFoundException("Nie znaleziono produktu.");
            if (DbContext.ProductStocks.Any(x => x.ProductId == id)
                || DbContext.OrderProducts.Any(x => x.ProductId == id))
                throw new InvalidOperationException("Nie można usunąć produktu powiązanego ze stanem magazynowym lub zamówieniem.");
            DbContext.Products.Remove(product);
            return true;
        });
    }

    public ProductVm AddOrUpdateProduct(AddOrUpdateProductVm model) => SaveProduct(model, replaceImage: true);

    public ProductVm UpdateProductDetails(AddOrUpdateProductVm model) => SaveProduct(model, replaceImage: false);

    public ProductVm SetStock(int id, int quantity)
    {
        if (id <= 0 || quantity < 0) throw new ArgumentException("Podaj produkt i nieujemny stan magazynowy.");
        var product = Write(() =>
        {
            var saved = DbContext.Products.Include(entry => entry.Stocks).SingleOrDefault(entry => entry.Id == id)
                ?? throw new KeyNotFoundException("Nie znaleziono produktu.");
            StockLedger.Set(saved, quantity);
            return saved;
        });
        return Mapper.Map<ProductVm>(product);
    }

    private ProductVm SaveProduct(AddOrUpdateProductVm model, bool replaceImage)
    {
        ArgumentNullException.ThrowIfNull(model);
        Guard.Id(model.Id);
        var creating = model.Id.GetValueOrDefault() == 0;
        if (creating && !replaceImage)
            throw new ArgumentException("Aktualizacja danych produktu wymaga dodatniego Id.", nameof(model.Id));
        Guard.Text(model.Name, nameof(model.Name));
        Guard.Text(model.Description, nameof(model.Description));
        if (replaceImage && model.ImageBytes is not { Length: > 0 })
            throw new ArgumentException("Obraz musi zawierać co najmniej jeden bajt.", nameof(model.ImageBytes));
        Guard.Money(model.Price, nameof(model.Price));
        if (!float.IsFinite(model.Weight) || model.Weight < 0)
            throw new ArgumentException("Waga musi być skończona i nieujemna.", nameof(model.Weight));

        var entity = Write(() =>
        {
            if (!DbContext.Categories.Any(x => x.Id == model.CategoryId))
                throw new KeyNotFoundException("Nie znaleziono kategorii.");
            if (!DbContext.Suppliers.Any(x => x.Id == model.SupplierId))
                throw new KeyNotFoundException("Nie znaleziono dostawcy.");
            var product = creating
                ? new Product()
                : DbContext.Products.Include(x => x.Stocks).SingleOrDefault(x => x.Id == model.Id)
                    ?? throw new KeyNotFoundException("Nie znaleziono produktu.");
            Mapper.Map(model, product);
            if (replaceImage) product.ImageBytes = model.ImageBytes.ToArray();
            if (creating) DbContext.Products.Add(product);
            return product;
        });
        return Mapper.Map<ProductVm>(entity);
    }

    public ProductVm? GetProduct(Expression<Func<Product, bool>> filter) => ReadOne<Product, ProductVm>(Query, filter);
    public IReadOnlyList<ProductVm> GetProducts(Expression<Func<Product, bool>>? filter = null) => ReadMany<Product, ProductVm>(Query, filter);
}
