using Dapper;
using OrderWebAPI.Data;
using OrderWebAPI.Entities;
using System.Data;

namespace OrderWebAPI.Repositories;

public class OrderRepository(MySqlConnectionProvider connectionProvider)
{
    public async Task<bool> CreateAsync(Order order, IDbTransaction transaction)
    {
        const string sql = @"
            INSERT INTO Orders (Id, Description, Price, Status, AddressId, BuyerId, SellerId, CreatedAt)
            VALUES (@Id, @Description, @Price, @Status, @AddressId, @BuyerId, @SellerId, @CreatedAt)";

        var connection = await connectionProvider.GetConnectionAsync();

        return (await connection.ExecuteAsync(sql, new
        {
            order.Id,
            order.Description,
            order.Price,
            Status = order.Status.ToString(),
            order.AddressId,
            order.BuyerId,
            order.SellerId,
            order.CreatedAt
        }, transaction)) > 0;
    }
}