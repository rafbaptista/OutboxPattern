using Dapper;
using PublisherWorker.Data;
using PublisherWorker.Entities;
using PublisherWorker.Enums;

namespace PublisherWorker.Repositories;
public class OutboxRepository(MySqlConnectionProvider connectionProvider)
{
    public async Task<IEnumerable<Outbox>> GetOutboxesAsync(OutboxStatus status = OutboxStatus.Pending, int limit = 50)
    {
        const string sql = @"SELECT Id, CreatedAt, EventType, ProcessedAt, Status, Content, AggregateId, AggregateType 
                             FROM Outbox 
                             WHERE Status = @status
                             ORDER BY CreatedAt ASC 
                             LIMIT @limit";

        using (var connection = await connectionProvider.GetConnectionAsync())
        {
            return await connection.QueryAsync<Outbox>(sql, new
            {
                status = status.ToString(),
                limit
            });
        }
    }

    public async Task UpdateStatusAsync(Outbox record)
    {
        const string sql = @"UPDATE Outbox
                             SET ProcessedAt = @ProcessedAt,
                             Status = @Status
                             WHERE Id = @Id";

        using (var connection = await connectionProvider.GetConnectionAsync())
        {
            await connection.ExecuteAsync(sql, new
            {
                record.ProcessedAt,
                Status = record.Status.ToString(),
                record.Id
            });
        }
    }
}
