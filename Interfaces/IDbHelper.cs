using System.Data;
using Npgsql;

namespace ChildApp_BRD.Interfaces
{
    public interface IDbHelper
    {
        T ExecuteProcedure<T>(string storedProcedureName, CommandType cmdType, params NpgsqlParameter[] parameters) where T : class, new();
    }
}
