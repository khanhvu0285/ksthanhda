using Hotel.Data;
using Microsoft.Data.SqlClient;

namespace Hotel.Infrastructure;

public sealed class DbHelper
{
    private readonly IDbConnectionFactory _connectionFactory;

    public DbHelper(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public SqlConnection CreateConnection() => _connectionFactory.CreateConnection();

    public SqlConnection GetConnection() => _connectionFactory.CreateConnection();
}
