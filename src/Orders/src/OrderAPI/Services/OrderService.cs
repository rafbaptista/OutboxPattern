using OrderWebAPI.Data;
using OrderWebAPI.Entities;
using OrderWebAPI.Repositories;
using System.Text.Json;

namespace OrderWebAPI.Services;

public class OrderService(
    UnitOfWork unitOfWork,
    OrderRepository orderRepository,
    OutboxRepository outboxRepository)
{
    public async Task CreateAsync(Order order)
    {
        var transaction = await unitOfWork.BeginTransactionAsync();

        await orderRepository.CreateAsync(order, transaction);

        Outbox outboxRecord = CreateOutboxRecord(order);
        await outboxRepository.CreateAsync(outboxRecord, transaction);
            
        try
        {
            await unitOfWork.CommitAsync();
        }
        catch
        {
            await unitOfWork.RollbackAsync();
        }
    }

    private Outbox CreateOutboxRecord(Order order) => new Outbox
    {
        EventType = "OrderCreated",
        Status = Enums.OutboxStatus.Pending,
        AggregateId = order.Id.ToString(),
        AggregateType = nameof(Order),
        Content = JsonSerializer.Serialize(order)
    };

}
