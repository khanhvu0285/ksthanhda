using System.Data;
using System.Data.Common;
using Hotel.Common;
using Microsoft.Data.SqlClient;

namespace Hotel.Infrastructure;

public abstract class SharedFunctions
{
    public static bool HasColumn(SqlDataReader reader, string columnName)
    {
        for (var i = 0; i < reader.FieldCount; i++)
        {
            if (string.Equals(reader.GetName(i), columnName, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    public static SqlParameter AddParam(
        SqlCommand command,
        string name,
        SqlDbType dbType,
        object? value,
        int? size = null)
    {
        var parameter = size.HasValue
            ? command.Parameters.Add(name, dbType, size.Value)
            : command.Parameters.Add(name, dbType);

        parameter.Value = value ?? DBNull.Value;
        return parameter;
    }

    public static int MapSqlResultCodeToHttpCode(int sqlResultCode) => sqlResultCode switch
    {
        1 => 200,
        -1 => 400,
        -2 => 404,
        -3 => 422,
        -4 => 409,
        _ => 500
    };

    protected static async Task<Result> ExecuteStoredProcedureAsync(
        DbHelper dbHelper,
        string procedureName,
        Action<SqlCommand> bindParameters,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        ILogger? logger = null,
        string? duplicateMessage = null,
        string? defaultErrorMessage = null,
        CancellationToken cancellationToken = default)
    {
        var conn = (SqlConnection?)(connection ?? dbHelper.GetConnection());
        if (conn is null) return Result.Fail(500, "Không thể kết nối cơ sở dữ liệu.");
        var shouldDispose = connection is null;

        try
        {
            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync(cancellationToken);

            await using var cmd = new SqlCommand(procedureName, conn, (SqlTransaction?)transaction)
            {
                CommandType = CommandType.StoredProcedure
            };

            bindParameters(cmd);

            var outCode = cmd.Parameters.Add("@ResultCode", SqlDbType.Int);
            outCode.Direction = ParameterDirection.Output;
            var outMessage = cmd.Parameters.Add("@ResultMessage", SqlDbType.NVarChar, 200);
            outMessage.Direction = ParameterDirection.Output;

            int? readerCode = null;
            string? readerMessage = null;

            await using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
            {
                if (await reader.ReadAsync(cancellationToken))
                {
                    if (HasColumn(reader, "ResultCode") && reader["ResultCode"] != DBNull.Value)
                        readerCode = Convert.ToInt32(reader["ResultCode"]);
                    if (HasColumn(reader, "ResultMessage") && reader["ResultMessage"] != DBNull.Value)
                        readerMessage = reader["ResultMessage"].ToString();
                }
            }

            var sqlCode = readerCode ?? (outCode.Value is int oc ? oc : -99);
            var sqlMessage = readerMessage ?? (outMessage.Value as string) ?? "Không có phản hồi từ cơ sở dữ liệu.";
            var httpCode = MapSqlResultCodeToHttpCode(sqlCode);

            return httpCode == 200 ? Result.Ok(sqlMessage) : Result.Fail(httpCode, sqlMessage);
        }
        catch (SqlException ex) when (ex.Number == 50000)
        {
            return Result.Fail(400, ex.Message);
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            logger?.LogWarning(ex, "Unique constraint violation executing {Procedure}.", procedureName);
            return Result.Fail(409, duplicateMessage ?? "Dữ liệu bị trùng lặp.");
        }
        catch (SqlException ex) when (ex.Number == 1205)
        {
            logger?.LogWarning(ex, "Deadlock detected executing {Procedure}.", procedureName);
            return Result.Fail(409, "Xung đột đồng thời, vui lòng thử lại.");
        }
        catch (SqlException ex)
        {
            logger?.LogError(ex, "SQL error executing {Procedure}.", procedureName);
            return Result.Fail(500, defaultErrorMessage ?? "Lỗi cơ sở dữ liệu khi xử lý yêu cầu.");
        }
        finally
        {
            if (shouldDispose) await conn.DisposeAsync();
        }
    }

    protected static async Task<Result<Guid>> ExecuteStoredProcedureWithIdAsync(
        DbHelper dbHelper,
        string procedureName,
        string idParamName,
        Guid idValue,
        Action<SqlCommand> bindParameters,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        ILogger? logger = null,
        string? duplicateMessage = null,
        string? defaultErrorMessage = null,
        CancellationToken cancellationToken = default)
    {
        var conn = (SqlConnection?)(connection ?? dbHelper.GetConnection());
        if (conn is null) return Result<Guid>.Fail(500, "Không thể kết nối cơ sở dữ liệu.");
        var shouldDispose = connection is null;

        try
        {
            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync(cancellationToken);

            await using var cmd = new SqlCommand(procedureName, conn, (SqlTransaction?)transaction)
            {
                CommandType = CommandType.StoredProcedure
            };

            var outId = cmd.Parameters.Add(idParamName, SqlDbType.UniqueIdentifier);
            outId.Direction = ParameterDirection.InputOutput;
            outId.Value = idValue;

            bindParameters(cmd);

            var outCode = cmd.Parameters.Add("@ResultCode", SqlDbType.Int);
            outCode.Direction = ParameterDirection.Output;
            var outMessage = cmd.Parameters.Add("@ResultMessage", SqlDbType.NVarChar, 200);
            outMessage.Direction = ParameterDirection.Output;

            int? readerCode = null;
            string? readerMessage = null;
            Guid? readerId = null;

            await using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
            {
                if (await reader.ReadAsync(cancellationToken))
                {
                    if (HasColumn(reader, "ResultCode") && reader["ResultCode"] != DBNull.Value)
                        readerCode = Convert.ToInt32(reader["ResultCode"]);
                    if (HasColumn(reader, "ResultMessage") && reader["ResultMessage"] != DBNull.Value)
                        readerMessage = reader["ResultMessage"].ToString();
                    if (HasColumn(reader, "NewId") && reader["NewId"] != DBNull.Value)
                        readerId = reader["NewId"] is Guid g ? g : Guid.Parse(reader["NewId"].ToString()!);
                    else if (HasColumn(reader, "Id") && reader["Id"] != DBNull.Value)
                        readerId = reader["Id"] is Guid g2 ? g2 : Guid.Parse(reader["Id"].ToString()!);
                }
            }

            var sqlCode = readerCode ?? (outCode.Value is int oc ? oc : -99);
            var sqlMessage = readerMessage ?? (outMessage.Value as string) ?? "Không có phản hồi từ cơ sở dữ liệu.";
            var httpCode = MapSqlResultCodeToHttpCode(sqlCode);

            if (httpCode != 200)
                return Result<Guid>.Fail(httpCode, sqlMessage);

            var finalId = readerId ?? (outId.Value is Guid gOut ? gOut : idValue);
            return Result<Guid>.Ok(finalId, sqlMessage);
        }
        catch (SqlException ex) when (ex.Number == 50000)
        {
            return Result<Guid>.Fail(400, ex.Message);
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            logger?.LogWarning(ex, "Unique constraint violation executing {Procedure}.", procedureName);
            return Result<Guid>.Fail(409, duplicateMessage ?? "Dữ liệu bị trùng lặp.");
        }
        catch (SqlException ex) when (ex.Number == 1205)
        {
            logger?.LogWarning(ex, "Deadlock detected executing {Procedure}.", procedureName);
            return Result<Guid>.Fail(409, "Xung đột đồng thời, vui lòng thử lại.");
        }
        catch (SqlException ex)
        {
            logger?.LogError(ex, "SQL error executing {Procedure}.", procedureName);
            return Result<Guid>.Fail(500, defaultErrorMessage ?? "Lỗi cơ sở dữ liệu khi xử lý yêu cầu.");
        }
        finally
        {
            if (shouldDispose) await conn.DisposeAsync();
        }
    }

    private const long MaxUploadImageBytes = 5 * 1024 * 1024;
    private static readonly string[] AllowedImageExtensions = [".jpg", ".jpeg", ".png", ".webp"];

    public static async Task<Result<byte[]?>> ReadImageBytesAsync(
        Microsoft.AspNetCore.Http.IFormFile? file,
        string label,
        CancellationToken cancellationToken = default)
    {
        if (file is null || file.Length == 0)
        {
            return Result<byte[]?>.Ok(null);
        }

        if (file.Length > MaxUploadImageBytes)
        {
            return Result<byte[]?>.Fail(400, $"Ảnh {label} vượt quá giới hạn 5MB.");
        }

        var ext = Path.GetExtension(file.FileName)?.ToLowerInvariant() ?? string.Empty;
        if (!AllowedImageExtensions.Contains(ext))
        {
            return Result<byte[]?>.Fail(400, $"Ảnh {label} chỉ hỗ trợ định dạng JPG, PNG hoặc WEBP.");
        }

        await using var ms = new MemoryStream();
        await file.CopyToAsync(ms, cancellationToken);
        return Result<byte[]?>.Ok(ms.ToArray());
    }
}
