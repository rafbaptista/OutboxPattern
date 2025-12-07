using OrderWebAPI.Enums;
using System.Text.Json.Serialization;

namespace OrderWebAPI.Entities;
public class Order
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Description { get; init; }
    public decimal Price { get; init; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public OrderStatus Status { get; init; }
    public int AddressId { get; init; }
    public Guid BuyerId { get; init; }
    public Guid SellerId { get; init; }
    public DateTime CreatedAt { get; init; } = DateTime.Now;
}