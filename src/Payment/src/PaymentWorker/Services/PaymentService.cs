using Amazon.SQS.Model;
using PaymentWorker.Data;
using PaymentWorker.Entities;
using PaymentWorker.Enums;
using PaymentWorker.Providers;
using PaymentWorker.Repositories;
using System.Text.Json;

namespace PaymentWorker.Services;

public class PaymentService(
    UnitOfWork unitOfWork,
    HistoryRepository historyRepository,
    OrderPaymentsRepository orderPaymentsRepository,
    QueueProvider queueProvider, 
    ILogger<PaymentService> logger)
{
    public async Task ProcessAsync()
    {
        IEnumerable<Message> messages = await ReceiveMessagesAsync();

        foreach (Message message in messages)
        {
            await ProcessMessageAsync(message);
        }
    }

    private async Task ProcessMessageAsync(Message message)
    {
        var outbox = JsonSerializer.Deserialize<Outbox>(message.Body);
        var order = JsonSerializer.Deserialize<Order>(outbox.Content);

        if (await CheckMessageAlreadyProcessed(outbox.Id, order.Id))
        {
            await DeleteMessageAsync(message);

            logger.LogInformation("Registro OutboxId: {outboxId}, OrderId: {orderId} já foi processado anteriormente", 
                outbox.Id, 
                order.Id);

            return;
        }

        var transaction = await unitOfWork.BeginTransactionAsync();

        var payment = CreatePayment(order);
        await orderPaymentsRepository.CreateAsync(payment, transaction);

        var history = CreateHistory(order, outbox);
        await historyRepository.CreateAsync(history, transaction);

        try
        {
            await unitOfWork.CommitAsync();
        }
        catch
        {
            await unitOfWork.RollbackAsync();
        }
        await DeleteMessageAsync(message);
        logger.LogInformation("Pagamento processado com sucesso");
    }

    private OrderPayment CreatePayment(Order order)
    {
        return new OrderPayment
        {
            OrderId = order.Id,
            PaymentType = PaymentType.CreditCard,
            Status = PaymentStatus.Pending
        };
    }

    private ProcessedPayment CreateHistory(Order order, Outbox outbox)
    {
        return new ProcessedPayment
        {
            OrderId = order.Id,
            OutboxId = outbox.Id
        };
    }

    private async Task<bool> CheckMessageAlreadyProcessed(Guid outboxId, Guid orderId)
    {
        return await historyRepository.Exists(outboxId, orderId);
    }

    private async Task<IEnumerable<Message>> ReceiveMessagesAsync() => await queueProvider.GetMessagesAsync();

    private async Task<bool> DeleteMessageAsync(Message message) => await queueProvider.DeleteMessageAsync(message);
}