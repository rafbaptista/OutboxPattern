namespace PublisherWorker.Enums;
public enum OutboxStatus
{
    Pending,
    Processing,
    Success,
    Failed
}