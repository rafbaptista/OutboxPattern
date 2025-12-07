using PaymentWorker.Enums;

namespace PaymentWorker.Entities;

public class OrderPayment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OrderId { get; set; }
    public PaymentType PaymentType { get; set; }

    public PaymentStatus Status { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}