using Microsoft.Data.SqlClient;

namespace Hotel.Data;

public sealed class SqlConnectionFactory : IDbConnectionFactory
{
    public const string ConnectionStringName = "HotelDb";

    private readonly string _connectionString;

    public SqlConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString(ConnectionStringName)
            ?? throw new InvalidOperationException(
                $"Connection string '{ConnectionStringName}' was not found. " +
                "Add it under \"ConnectionStrings\" in appsettings.json.");
    }

    public SqlConnection CreateConnection() => new(_connectionString);
}
