using Microsoft.Data.SqlClient;

namespace Hotel.Data;

/// <summary>
/// Creates SQL Server connections for the Hotel database.
/// Register once in DI, then call CreateConnection() wherever a connection is needed.
/// </summary>
public interface IDbConnectionFactory
{
    /// <summary>
    /// Creates a new, closed connection. The caller owns and must dispose it.
    /// </summary>
    SqlConnection CreateConnection();
}
