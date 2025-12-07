namespace PaymentWorker.Entities;
public class ProcessedPayment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OutboxId { get; set; }
    public Guid OrderId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}