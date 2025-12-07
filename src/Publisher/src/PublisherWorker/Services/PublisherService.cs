using PublisherWorker.Entities;
using PublisherWorker.Providers;
using PublisherWorker.Repositories;
using System.Text.Json;

namespace PublisherWorker.Services;
public class PublisherService(
    OutboxRepository outboxRepository,
    QueueProvider queueProvider, 
    ILogger<PublisherService> logger)
{
    public async Task RunAsync()
    {
        IEnumerable<Outbox> records = await outboxRepository.GetOutboxesAsync();

        foreach (Outbox record in records)
        {
            await ProcessMessage(record);
        }
    }

    private async Task ProcessMessage(Outbox record)
    {
        string content = JsonSerializer.Serialize(record);
        bool sucess = await queueProvider.Publish(content);

        if (sucess)
        {
            record.UpdateToSuccessStatus();
            await outboxRepository.UpdateStatusAsync(record);
            logger.LogInformation("Registro processado com sucesso");
        }
    }
}