using WebStore.DAL.EF;
using WebStore.Model.DataModels;

namespace WebStore.Services.ConcreteServices;

internal static class StockLedger
{
    public static void Set(Product product, int quantity)
    {
        var rows = product.Stocks.OrderBy(stock => stock.Id).ToList();
        var delta = quantity - rows.Sum(stock => (long)stock.Quantity);
        Apply(rows, delta, stock => product.Stocks.Add(stock));
    }

    public static void ApplyOrder(ApplicationDbContext db, IReadOnlyDictionary<int, int> before, IReadOnlyDictionary<int, int> after)
    {
        foreach (var id in before.Keys.Union(after.Keys).Order())
        {
            var delta = before.GetValueOrDefault(id) - after.GetValueOrDefault(id);
            if (delta == 0) continue;
            var rows = db.ProductStocks.Where(stock => stock.ProductId == id).OrderBy(stock => stock.Id).ToList();
            Apply(rows, delta, stock =>
            {
                stock.ProductId = id;
                db.ProductStocks.Add(stock);
            });
        }
    }

    private static void Apply(List<ProductStock> rows, long delta, Action<ProductStock> add)
    {
        var available = rows.Sum(stock => (long)stock.Quantity);
        if (available + delta < 0)
            throw new InvalidOperationException("Stan magazynowy nie wystarcza do zapisania zamówienia.");
        if (available + delta > int.MaxValue)
            throw new InvalidOperationException("Stan magazynowy przekracza maksymalną liczbę sztuk.");
        if (delta > 0)
        {
            if (rows.Count == 0) add(new ProductStock { Quantity = (int)delta });
            else rows[0].Quantity += (int)delta;
            return;
        }

        foreach (var row in rows)
        {
            if (delta == 0) break;
            var taken = (int)Math.Min(row.Quantity, -delta);
            row.Quantity -= taken;
            delta += taken;
        }
    }
}
