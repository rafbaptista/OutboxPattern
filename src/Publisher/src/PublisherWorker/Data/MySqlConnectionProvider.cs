using MySqlConnector;

namespace PublisherWorker.Data;
public class MySqlConnectionProvider 
{
    private const string _connectionString = "Server=localhost; Port=3306; Database=outboxpatterndemo_database; Uid=user; Pwd=password; SslMode=None; AllowPublicKeyRetrieval=True;";

    public async Task<MySqlConnection> GetConnectionAsync()
    {
        MySqlConnection connection = new(_connectionString);
        await connection.OpenAsync();
        return connection;
    }
}