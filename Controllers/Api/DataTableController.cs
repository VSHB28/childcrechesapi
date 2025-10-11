using ChildCreches.Services;
using ChildCreches.Utils;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using Npgsql;

namespace ChildCreches.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class DataTableController : ControllerBase
{
    private readonly DataTableService _dataTableService;
    private readonly ILogger<DataTableController> _logger;

    public DataTableController(DataTableService dataTableService, ILogger<DataTableController> logger)
    {
        _dataTableService = dataTableService;
        _logger = logger;
    }

    [HttpPost("stored-procedure")]
    public ActionResult<object> ExecuteStoredProcedure([FromForm] string procedureName, [FromForm] string? param1 = null, [FromForm] string? param2 = null, [FromForm] string? param3 = null, [FromForm] string? param4 = null, [FromForm] string? param5 = null)
    {
        try
        {
            if (string.IsNullOrEmpty(procedureName))
            {
                return BadRequest(new { Error = "Procedure name is required" });
            }

            var parameters = new List<NpgsqlParameter>();
            if (!string.IsNullOrEmpty(param1)) parameters.Add(new NpgsqlParameter("@param1", param1));
            if (!string.IsNullOrEmpty(param2)) parameters.Add(new NpgsqlParameter("@param2", param2));
            if (!string.IsNullOrEmpty(param3)) parameters.Add(new NpgsqlParameter("@param3", param3));
            if (!string.IsNullOrEmpty(param4)) parameters.Add(new NpgsqlParameter("@param4", param4));
            if (!string.IsNullOrEmpty(param5)) parameters.Add(new NpgsqlParameter("@param5", param5));

            var dataTable = _dataTableService.ExecuteStoredProcedure(procedureName, parameters.ToArray());
            
            return Ok(new
            {
                ProcedureName = procedureName,
                Parameters = new { param1, param2, param3, param4, param5 },
                RowCount = dataTable.Rows.Count,
                ColumnCount = dataTable.Columns.Count,
                Data = dataTable.ToJson()
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing stored procedure: {ProcedureName}", procedureName);
            return StatusCode(500, new { Error = "Failed to execute stored procedure", Details = ex.Message });
        }
    }

    [HttpPost("stored-procedure/no-params")]
    public ActionResult<object> ExecuteStoredProcedureNoParams([FromForm] string procedureName)
    {
        try
        {
            if (string.IsNullOrEmpty(procedureName))
            {
                return BadRequest(new { Error = "Procedure name is required" });
            }

            var dataTable = _dataTableService.ExecuteStoredProcedure(procedureName);
            
            return Ok(new
            {
                ProcedureName = procedureName,
                RowCount = dataTable.Rows.Count,
                ColumnCount = dataTable.Columns.Count,
                Data = dataTable.ToJson()
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing stored procedure: {ProcedureName}", procedureName);
            return StatusCode(500, new { Error = "Failed to execute stored procedure", Details = ex.Message });
        }
    }

    [HttpPost("query-dataset")]
    public ActionResult<object> ExecuteQueryDataSet([FromBody] QueryRequest request)
    {
        try
        {
            var parameters = request.Parameters?.Select(p => new NpgsqlParameter(p.Name, p.Value)).ToArray() ?? Array.Empty<NpgsqlParameter>();
            var dataSet = _dataTableService.ExecuteQueryDataSet(request.Query, parameters);
            
            return Ok(new
            {
                Query = request.Query,
                TableCount = dataSet.Tables.Count,
                Tables = dataSet.Tables.Cast<DataTable>().Select(table => new
                {
                    TableName = table.TableName,
                    RowCount = table.Rows.Count,
                    ColumnCount = table.Columns.Count,
                    Data = table.ToJson()
                }).ToList()
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing query DataSet: {Query}", request.Query);
            return StatusCode(500, new { Error = "Failed to execute query", Details = ex.Message });
        }
    }

    [HttpPost("stored-procedure/json")]
    public ActionResult<string> ExecuteStoredProcedureAsJson([FromForm] string procedureName, [FromForm] string? param1 = null, [FromForm] string? param2 = null, [FromForm] string? param3 = null, [FromForm] string? param4 = null, [FromForm] string? param5 = null)
    {
        try
        {
            if (string.IsNullOrEmpty(procedureName))
            {
                return BadRequest("Procedure name is required");
            }

            var parameters = new List<NpgsqlParameter>();
            if (!string.IsNullOrEmpty(param1)) parameters.Add(new NpgsqlParameter("@param1", param1));
            if (!string.IsNullOrEmpty(param2)) parameters.Add(new NpgsqlParameter("@param2", param2));
            if (!string.IsNullOrEmpty(param3)) parameters.Add(new NpgsqlParameter("@param3", param3));
            if (!string.IsNullOrEmpty(param4)) parameters.Add(new NpgsqlParameter("@param4", param4));
            if (!string.IsNullOrEmpty(param5)) parameters.Add(new NpgsqlParameter("@param5", param5));

            var jsonResult = _dataTableService.ExecuteStoredProcedureAsJson(procedureName, parameters.ToArray());
            return Ok(jsonResult);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing stored procedure as JSON: {ProcedureName}", procedureName);
            return StatusCode(500, "Failed to execute stored procedure");
        }
    }

    [HttpPost("stored-procedure/json/no-params")]
    public ActionResult<string> ExecuteStoredProcedureAsJsonNoParams([FromForm] string procedureName)
    {
        try
        {
            if (string.IsNullOrEmpty(procedureName))
            {
                return BadRequest("Procedure name is required");
            }

            var jsonResult = _dataTableService.ExecuteStoredProcedureAsJson(procedureName);
            return Ok(jsonResult);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing stored procedure as JSON: {ProcedureName}", procedureName);
            return StatusCode(500, "Failed to execute stored procedure");
        }
    }

    [HttpPost("stored-procedure/json/schema")]
    public ActionResult<string> ExecuteStoredProcedureAsJsonWithSchema([FromForm] string procedureName, [FromForm] string? param1 = null, [FromForm] string? param2 = null, [FromForm] string? param3 = null, [FromForm] string? param4 = null, [FromForm] string? param5 = null)
    {
        try
        {
            if (string.IsNullOrEmpty(procedureName))
            {
                return BadRequest("Procedure name is required");
            }

            var parameters = new List<NpgsqlParameter>();
            if (!string.IsNullOrEmpty(param1)) parameters.Add(new NpgsqlParameter("@param1", param1));
            if (!string.IsNullOrEmpty(param2)) parameters.Add(new NpgsqlParameter("@param2", param2));
            if (!string.IsNullOrEmpty(param3)) parameters.Add(new NpgsqlParameter("@param3", param3));
            if (!string.IsNullOrEmpty(param4)) parameters.Add(new NpgsqlParameter("@param4", param4));
            if (!string.IsNullOrEmpty(param5)) parameters.Add(new NpgsqlParameter("@param5", param5));

            var jsonResult = _dataTableService.ExecuteStoredProcedureAsJsonWithSchema(procedureName, parameters.ToArray());
            return Ok(jsonResult);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing stored procedure as JSON with schema: {ProcedureName}", procedureName);
            return StatusCode(500, "Failed to execute stored procedure");
        }
    }

    [HttpPost("stored-procedure/json/schema/no-params")]
    public ActionResult<string> ExecuteStoredProcedureAsJsonWithSchemaNoParams([FromForm] string procedureName)
    {
        try
        {
            if (string.IsNullOrEmpty(procedureName))
            {
                return BadRequest("Procedure name is required");
            }

            var jsonResult = _dataTableService.ExecuteStoredProcedureAsJsonWithSchema(procedureName);
            return Ok(jsonResult);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing stored procedure as JSON with schema: {ProcedureName}", procedureName);
            return StatusCode(500, "Failed to execute stored procedure");
        }
    }
}

public class QueryRequest
{
    public string Query { get; set; } = string.Empty;
    public List<ParameterModel>? Parameters { get; set; } = null;
}

public class ParameterModel
{
    public string Name { get; set; } = string.Empty;
    public object Value { get; set; } = string.Empty;
    public string? Type { get; set; } = null;
    public string? Direction { get; set; } = "Input";
}