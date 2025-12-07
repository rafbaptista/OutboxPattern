using Dapper;
using OrderWebAPI.Data;
using OrderWebAPI.Entities;
using System.Data;

namespace OrderWebAPI.Repositories;
public class OutboxRepository(MySqlConnectionProvider connectionProvider)
{
    public async Task<bool> CreateAsync(Outbox outboxRecord, IDbTransaction transaction)
    {
        const string sql = @"
            INSERT INTO Outbox (Id, CreatedAt, ProcessedAt, EventType, Status, Content, AggregateId, AggregateType)
            VALUES (@Id, @CreatedAt, @ProcessedAt, @EventType, @Status, @Content, @AggregateId, @AggregateType)";

        var connection = await connectionProvider.GetConnectionAsync();

        return await (connection.ExecuteAsync(sql, new
        {
            outboxRecord.Id,
            outboxRecord.CreatedAt,
            outboxRecord.ProcessedAt,
            outboxRecord.EventType,
            Status = outboxRecord.Status.ToString(),
            outboxRecord.Content,
            outboxRecord.AggregateId,
            outboxRecord.AggregateType
        }, transaction)) > 0;
    }
}