using MySqlConnector;
using System.Data;

namespace PaymentWorker.Data;

public class UnitOfWork(MySqlConnectionProvider connectionProvider)
{
    private MySqlConnection? _connection;
    private MySqlTransaction? _transaction;
    public async Task<IDbTransaction> BeginTransactionAsync()
    {
        _connection ??= await connectionProvider.GetConnectionAsync();
        _transaction ??= await _connection.BeginTransactionAsync();
        return _transaction;
    }

    public async Task CommitAsync()
    {
        if (_transaction is not null)
            await _transaction.CommitAsync();
    }
    public async Task RollbackAsync()
    {
        if (_transaction is not null)
            await _transaction.RollbackAsync();
    }

}
