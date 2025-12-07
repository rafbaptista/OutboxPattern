namespace PaymentWorker.Entities;
public class Order
{
    public Guid Id { get; set; } 
    public string Description { get; set; }
    public decimal Price { get; set; }
    public string Status { get; set; }
    public int AddressId { get; set; }
    public Guid BuyerId { get; set; }
    public Guid SellerId { get; set; }
    public DateTime CreatedAt { get; set; } 
}