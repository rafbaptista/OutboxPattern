using MySqlConnector;
using System.Data;

namespace PaymentWorker.Data;
public class MySqlConnectionProvider : IDisposable
{
    private MySqlConnection? _connection;

    private const string _connectionString = "Server=localhost; Port=3306; Database=outboxpatterndemo_database; Uid=user; Pwd=password; SslMode=None; AllowPublicKeyRetrieval=True;";

    public async Task<MySqlConnection> GetConnectionAsync()
    {
        _connection ??= new(_connectionString);

        if (_connection.State == ConnectionState.Closed)
            await _connection.OpenAsync();

        return _connection;
    }
    public void Dispose() => _connection?.Dispose();
}