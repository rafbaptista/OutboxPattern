using Dapper;
using PaymentWorker.Data;
using PaymentWorker.Entities;
using System.Data;

namespace PaymentWorker.Repositories;
public class OrderPaymentsRepository(MySqlConnectionProvider connectionProvider)
{
    public async Task<bool> CreateAsync(OrderPayment payment, IDbTransaction transaction)
    {
        const string sql = @"
            INSERT INTO OrderPayments (Id, OrderId, PaymentType, Status, CreatedAt)
            VALUES (@Id, @OrderId, @PaymentType, @Status, @CreatedAt)";

        var connection = await connectionProvider.GetConnectionAsync();

        return (await connection.ExecuteAsync(sql, new
        {
            payment.Id,
            payment.OrderId,
            PaymentType = payment.PaymentType.ToString(),
            Status = payment.Status.ToString(),
            payment.CreatedAt
        }, transaction)) > 0;
    }
}