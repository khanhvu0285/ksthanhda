using System.Data;
using Microsoft.Data.SqlClient;

namespace Hotel.Infrastructure;

public sealed class TransactionContext : IAsyncDisposable
{
    public SqlConnection Connection { get; }
    public SqlTransaction Transaction { get; }

    private bool _completed;

    internal TransactionContext(SqlConnection connection, SqlTransaction transaction)
    {
        Connection = connection;
        Transaction = transaction;
    }

    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        if (_completed) return;
        await Transaction.CommitAsync(cancellationToken);
        _completed = true;
    }

    public async Task RollbackAsync(CancellationToken cancellationToken = default)
    {
        if (_completed) return;
        await Transaction.RollbackAsync(cancellationToken);
        _completed = true;
    }

    public async ValueTask DisposeAsync()
    {
        if (!_completed)
        {
            try
            {
                await Transaction.RollbackAsync(CancellationToken.None);
            }
            catch
            {
                // Connection may already be closed or broken.
            }
        }

        await Transaction.DisposeAsync();
        await Connection.DisposeAsync();
    }
}

public sealed class TransactionHelper
{
    private readonly DbHelper _dbHelper;

    public TransactionHelper(DbHelper dbHelper)
    {
        _dbHelper = dbHelper;
    }

    public async Task<TransactionContext> BeginAsync(
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted,
        CancellationToken cancellationToken = default)
    {
        var connection = _dbHelper.GetConnection();
        await connection.OpenAsync(cancellationToken);

        var transaction = (SqlTransaction)await connection.BeginTransactionAsync(isolationLevel, cancellationToken);
        return new TransactionContext(connection, transaction);
    }
}
