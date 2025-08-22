using System.Data;
using Npgsql;
using ChildApp_BRD.Interfaces;
using Newtonsoft.Json;

namespace ChildApp_BRD.Services
{
    public class DbHelper : IDbHelper
    {
        private readonly string _connectionString;

        public DbHelper(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ApplicationDBContext") 
                ?? throw new InvalidOperationException("Connection string not configured");
        }

        public T ExecuteProcedure<T>(string storedProcedureName, CommandType cmdType, params NpgsqlParameter[] parameters) where T : class, new()
        {
            using var connection = new NpgsqlConnection(_connectionString);
            using var command = new NpgsqlCommand(storedProcedureName, connection)
            {
                CommandType = cmdType,
                CommandTimeout = 30
            };

            if (parameters != null)
            {
                command.Parameters.AddRange(parameters);
            }

            connection.Open();

            using var reader = command.ExecuteReader();
            var result = new T();

            if (reader.HasRows && reader.Read())
            {
                // Map the result to the generic type T
                var properties = typeof(T).GetProperties();
                foreach (var property in properties)
                {
                    if (reader.HasColumn(property.Name) && !reader.IsDBNull(property.Name))
                    {
                        var value = reader[property.Name];
                        property.SetValue(result, Convert.ChangeType(value, property.PropertyType));
                    }
                }
            }

            return result;
        }
    }

    // Extension method to check if DataReader has column
    public static class DataReaderExtensions
    {
        public static bool HasColumn(this IDataReader reader, string columnName)
        {
            for (int i = 0; i < reader.FieldCount; i++)
            {
                if (reader.GetName(i).Equals(columnName, StringComparison.InvariantCultureIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
