using Npgsql;
using System.Data;
using System.Text.Json;

namespace ChildCreches.Utils;

public static class DataTableUtils
{
    public static DataTable ExecuteStoredProcedure(string connectionString, string procedureName, params NpgsqlParameter[] parameters)
    {
        using var connection = new NpgsqlConnection(connectionString);
        using var command = new NpgsqlCommand(procedureName, connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        if (parameters != null)
        {
            command.Parameters.AddRange(parameters);
        }

        using var adapter = new NpgsqlDataAdapter(command);
        var dataTable = new DataTable();
        adapter.Fill(dataTable);

        return dataTable;
    }

    public static DataTable ExecuteStoredProcedure(string connectionString, string procedureName)
    {
        using var connection = new NpgsqlConnection(connectionString);
        using var command = new NpgsqlCommand(procedureName, connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        using var adapter = new NpgsqlDataAdapter(command);
        var dataTable = new DataTable();
        adapter.Fill(dataTable);

        return dataTable;
    }

    public static DataTable ExecuteQuery(string connectionString, string query, params NpgsqlParameter[] parameters)
    {
        using var connection = new NpgsqlConnection(connectionString);
        using var command = new NpgsqlCommand(query, connection);

        if (parameters != null)
        {
            command.Parameters.AddRange(parameters);
        }

        using var adapter = new NpgsqlDataAdapter(command);
        var dataTable = new DataTable();
        adapter.Fill(dataTable);

        return dataTable;
    }

    public static DataSet ExecuteQueryDataSet(string connectionString, string query, params NpgsqlParameter[] parameters)
    {
        using var connection = new NpgsqlConnection(connectionString);
        using var command = new NpgsqlCommand(query, connection);

        if (parameters != null)
        {
            command.Parameters.AddRange(parameters);
        }

        using var adapter = new NpgsqlDataAdapter(command);
        var dataSet = new DataSet();
        adapter.Fill(dataSet);

        return dataSet;
    }

    public static string ToJson(this DataTable dataTable, bool includeSchema = false)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = false, // Compact JSON like Program.cs
            PropertyNamingPolicy = null, // Keep original property names like Program.cs
            Converters = { new DateTimeConverter(), new DateTimeNullableConverter() } // Use custom DateTime formatting
        };

        if (includeSchema)
        {
            var result = new
            {
                Schema = new
                {
                    TableName = dataTable.TableName,
                    Columns = dataTable.Columns.Cast<DataColumn>().Select(c => new
                    {
                        Name = c.ColumnName,
                        Type = c.DataType.Name,
                        AllowNull = c.AllowDBNull,
                        MaxLength = c.MaxLength
                    }).ToList()
                },
                Data = dataTable.Rows.Cast<DataRow>().Select(row =>
                    dataTable.Columns.Cast<DataColumn>().ToDictionary(
                        col => col.ColumnName,
                        col => row[col] == DBNull.Value ? null : row[col]
                    )).ToList()
            };
            return JsonSerializer.Serialize(result, options);
        }
        else
        {
            var data = dataTable.Rows.Cast<DataRow>().Select(row =>
                dataTable.Columns.Cast<DataColumn>().ToDictionary(
                    col => col.ColumnName,
                    col => row[col] == DBNull.Value ? null : row[col]
                )).ToList();
            return JsonSerializer.Serialize(data, options);
        }
    }

    public static string ExecuteStoredProcedureAsJson(string connectionString, string procedureName, params NpgsqlParameter[] parameters)
    {
        var dataTable = ExecuteStoredProcedure(connectionString, procedureName, parameters);
        return dataTable.ToJson();
    }

    public static string ExecuteStoredProcedureAsJson(string connectionString, string procedureName)
    {
        var dataTable = ExecuteStoredProcedure(connectionString, procedureName);
        return dataTable.ToJson();
    }

    public static string ExecuteStoredProcedureAsJsonWithSchema(string connectionString, string procedureName, params NpgsqlParameter[] parameters)
    {
        var dataTable = ExecuteStoredProcedure(connectionString, procedureName, parameters);
        return dataTable.ToJson(true);
    }

    public static string ExecuteStoredProcedureAsJsonWithSchema(string connectionString, string procedureName)
    {
        var dataTable = ExecuteStoredProcedure(connectionString, procedureName);
        return dataTable.ToJson(true);
    }
}