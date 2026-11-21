using Newtonsoft.Json;
using WebStore.ViewModels.VM;

namespace WebStore.Web.Api;

public sealed class ProductWriteRequest
{
    public int? Id { get; set; }

    [JsonRequired]
    public string Name { get; set; } = "";

    [JsonRequired]
    public string Description { get; set; } = "";

    [JsonRequired]
    public byte[] ImageBytes { get; set; } = [];

    [JsonRequired]
    public decimal Price { get; set; }

    [JsonRequired]
    public float Weight { get; set; }

    [JsonRequired]
    public int CategoryId { get; set; }

    [JsonRequired]
    public int SupplierId { get; set; }

    public AddOrUpdateProductVm ToServiceModel() => new()
    {
        Id = Id,
        Name = Name,
        Description = Description,
        ImageBytes = ImageBytes,
        Price = Price,
        Weight = Weight,
        CategoryId = CategoryId,
        SupplierId = SupplierId
    };
}
