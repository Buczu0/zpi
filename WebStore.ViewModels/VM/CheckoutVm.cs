using System.ComponentModel.DataAnnotations;

namespace WebStore.ViewModels.VM;

public class ShippingAddressVm
{
    [Required, StringLength(120)]
    public string Street { get; set; } = "";
    [Required, StringLength(20)]
    public string BuildingNumber { get; set; } = "";
    [StringLength(20)]
    public string? ApartmentNumber { get; set; }
    [Required, RegularExpression("^[0-9]{2}-[0-9]{3}$")]
    public string PostalCode { get; set; } = "";
    [Required, StringLength(100)]
    public string City { get; set; } = "";
}

public sealed class OrderDeliveryVm : ShippingAddressVm
{
    public string DeliveryMethod { get; set; } = "";
    public string PaymentMethod { get; set; } = "";
}

public sealed class CheckoutVm
{
    public Guid CheckoutKey { get; set; }
    [Required]
    public ShippingAddressVm Address { get; set; } = new();
    [Required, MinLength(1)]
    public List<CheckoutLineVm> Items { get; set; } = [];
}

public sealed class CheckoutLineVm
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
    [Required]
    public decimal? ExpectedUnitPrice { get; set; }
}
