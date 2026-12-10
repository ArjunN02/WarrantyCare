using Npgsql;
using NpgsqlTypes;
using Dapper;
using System.Data;

namespace WarrantyCare.Infrastructure.Persistence;

public sealed record ProcedureStatus(int StatusCode, string Message);
public sealed record CursorProcedureResult<T>(IReadOnlyList<T> Data, ProcedureStatus Status);

public sealed class CursorProcedureExecutor(NpgsqlDataSource dataSource)
{
    static CursorProcedureExecutor() => DefaultTypeMap.MatchNamesWithUnderscores = true;

    public async Task<CursorProcedureResult<T>> ExecuteAsync<T>(string callSql, Action<NpgsqlCommand>? addInputParameters = null)
    {
        await using var connection = await dataSource.OpenConnectionAsync();
        await using var transaction = await connection.BeginTransactionAsync();
        await using var command = new NpgsqlCommand(callSql, connection, transaction);
        addInputParameters?.Invoke(command);
        command.Parameters.Add(new NpgsqlParameter("p_data", NpgsqlDbType.Refcursor)
        {
            Direction = ParameterDirection.InputOutput,
            Value = "p_data_cursor"
        });
        command.Parameters.Add(new NpgsqlParameter("p_status", NpgsqlDbType.Refcursor)
        {
            Direction = ParameterDirection.InputOutput,
            Value = "p_status_cursor"
        });

        await command.ExecuteNonQueryAsync();
        var rows = (await connection.QueryAsync<T>(new CommandDefinition("FETCH ALL IN p_data_cursor", transaction: transaction))).AsList();
        var status = await connection.QuerySingleAsync<ProcedureStatus>(new CommandDefinition("FETCH ALL IN p_status_cursor", transaction: transaction));
        await transaction.CommitAsync();
        return new CursorProcedureResult<T>(rows, status);
    }
}



