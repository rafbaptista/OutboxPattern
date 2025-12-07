using PublisherWorker.Enums;
using System.Text.Json.Serialization;

namespace PublisherWorker.Entities;
public class Outbox
{
    public Guid Id { get; set; } 
    public DateTime CreatedAt { get; set; } 
    public DateTime? ProcessedAt { get; set; }
    public string EventType { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public OutboxStatus Status { get; set; }
    public string Content { get; set; }
    public string AggregateId { get; set; }
    public string AggregateType { get; set; }

    public void UpdateToSuccessStatus()
    {
        Status = OutboxStatus.Success;
        ProcessedAt = DateTime.Now;
    }
}
