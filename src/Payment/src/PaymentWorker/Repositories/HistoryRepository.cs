using Dapper;
using PaymentWorker.Data;
using PaymentWorker.Entities;
using System.Data;

namespace PaymentWorker.Repositories;
public class HistoryRepository(MySqlConnectionProvider connectionProvider)
{
    public async Task<bool> CreateAsync(ProcessedPayment processedPayment, IDbTransaction transaction)
    {
        const string sql = @"
            INSERT INTO ProcessedPayments (Id, OrderId, OutboxId, CreatedAt)
            VALUES (@Id, @OrderId, @OutboxId, @CreatedAt)";

        var connection = await connectionProvider.GetConnectionAsync();

        return (await connection.ExecuteAsync(sql, new
        {
            processedPayment.Id,
            processedPayment.OrderId,
            processedPayment.OutboxId,
            processedPayment.CreatedAt
        }, transaction)) > 0;
    }

    public async Task<bool> Exists(Guid outboxId, Guid orderId)
    {
        const string sql = @"SELECT 1 
                             FROM ProcessedPayments
                             WHERE OrderId = @orderId OR OutboxId = @outboxId
                             LIMIT 1;";

        var connection = await connectionProvider.GetConnectionAsync();

        return await connection.QueryFirstOrDefaultAsync<bool>(sql, new
        {
            orderId,
            outboxId
        });
    }
}