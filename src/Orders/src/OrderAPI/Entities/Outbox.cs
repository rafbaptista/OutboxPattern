using OrderWebAPI.Enums;

namespace OrderWebAPI.Entities;

public class Outbox
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public DateTime CreatedAt { get; init; } = DateTime.Now;
    public DateTime? ProcessedAt { get; set; }
    public string EventType { get; init; }
    public OutboxStatus Status { get; init; }
    public string Content { get; init; }
    public string AggregateId { get; init; }
    public string AggregateType { get; init; }

}