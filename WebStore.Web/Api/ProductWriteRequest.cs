using Newtonsoft.Json;
using WebStore.ViewModels.VM;

namespace WebStore.Web.Api;

public abstract class ProductFieldsRequest
{
    public int? Id { get; set; }

    [JsonRequired]
    public string Name { get; set; } = "";

    [JsonRequired]
    public string Description { get; set; } = "";

    [JsonRequired]
    public decimal Price { get; set; }

    [JsonRequired]
    public float Weight { get; set; }

    [JsonRequired]
    public int CategoryId { get; set; }

    [JsonRequired]
    public int SupplierId { get; set; }

    public AddOrUpdateProductVm ToServiceModel(byte[] imageBytes) => new()
    {
        Id = Id,
        Name = Name,
        Description = Description,
        ImageBytes = imageBytes,
        Price = Price,
        Weight = Weight,
        CategoryId = CategoryId,
        SupplierId = SupplierId
    };
}

public sealed class ProductWriteRequest : ProductFieldsRequest
{
    [JsonRequired]
    public byte[] ImageBytes { get; set; } = [];
}

public sealed class ProductUpdateRequest : ProductFieldsRequest
{
    [JsonProperty(Required = Required.DisallowNull)]
    public byte[]? ImageBytes { get; set; }
}
