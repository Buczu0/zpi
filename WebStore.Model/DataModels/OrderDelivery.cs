namespace WebStore.Model.DataModels;

public sealed class OrderDelivery
{
    public string Street { get; set; } = "";
    public string BuildingNumber { get; set; } = "";
    public string? ApartmentNumber { get; set; }
    public string PostalCode { get; set; } = "";
    public string City { get; set; } = "";
    public string DeliveryMethod { get; set; } = "courier";
    public string PaymentMethod { get; set; } = "cashOnDelivery";
}
