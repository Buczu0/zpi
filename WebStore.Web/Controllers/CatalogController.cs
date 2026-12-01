using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using WebStore.DAL.EF;
using WebStore.Model.DataModels;

namespace WebStore.Web.Controllers;

public sealed record CatalogProduct(int Id, string Name, string Description, decimal Price, int CategoryId, string Category, int Quantity);
public sealed record CatalogCategory(int Id, string Name);
public sealed record CatalogPage(IReadOnlyList<CatalogProduct> Products, IReadOnlyList<CatalogCategory> Categories, int Total, int PageSize);

[ApiController]
[AllowAnonymous]
[Route("api/catalog")]
public sealed class CatalogController(ApplicationDbContext db) : ControllerBase
{
    private static readonly Expression<Func<Product, CatalogProduct>> PublicFields =
        product => new CatalogProduct(product.Id, product.Name, product.Description, product.Price, product.CategoryId,
            product.Category.Name, product.Stocks.Sum(stock => stock.Quantity));

    [HttpGet]
    public async Task<CatalogPage> List([StringLength(100)] string? search, [Range(1, int.MaxValue)] int? category,
        [Range(1, 1000000)] int page = 1, CancellationToken cancellation = default)
    {
        const int pageSize = 12;
        var query = db.Products.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(product => product.Name.Contains(term));
        }
        if (category.HasValue) query = query.Where(product => product.CategoryId == category.Value);
        var total = await query.CountAsync(cancellation);
        var products = await query.OrderBy(product => product.Name).ThenBy(product => product.Id)
            .Skip((page - 1) * pageSize).Take(pageSize).Select(PublicFields).ToListAsync(cancellation);
        var categories = await db.Categories.OrderBy(entry => entry.Name).ThenBy(entry => entry.Id)
            .Select(entry => new CatalogCategory(entry.Id, entry.Name)).ToListAsync(cancellation);
        return new CatalogPage(products, categories, total, pageSize);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CatalogProduct>> Get(int id, CancellationToken cancellation) =>
        Ok(await db.Products.Where(entry => entry.Id == id).Select(PublicFields).SingleOrDefaultAsync(cancellation)
            ?? throw new KeyNotFoundException("Nie znaleziono produktu."));

    [HttpGet("{id:int}/image")]
    public async Task<IActionResult> Image(int id, CancellationToken cancellation)
    {
        var bytes = await db.Products.Where(entry => entry.Id == id).Select(entry => entry.ImageBytes)
            .SingleOrDefaultAsync(cancellation);
        var format = bytes is null ? null : RasterFormat(bytes);
        if (format is null) return NotFound();
        Response.Headers["X-Content-Type-Options"] = "nosniff";
        return File(bytes!, format);
    }

    private static string? RasterFormat(ReadOnlySpan<byte> bytes)
    {
        if (bytes.StartsWith(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 })) return "image/png";
        if (bytes.StartsWith(new byte[] { 255, 216, 255 })) return "image/jpeg";
        if (bytes.StartsWith("GIF87a"u8) || bytes.StartsWith("GIF89a"u8)) return "image/gif";
        if (bytes.Length >= 12 && bytes.StartsWith("RIFF"u8) && bytes[8..].StartsWith("WEBP"u8)) return "image/webp";
        return null;
    }
}
