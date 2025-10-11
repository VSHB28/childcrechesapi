using ChildCreches.Services;
using ChildCreches.Utils;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using System.Data;

namespace ChildCreches.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class StoredProcedureController : ControllerBase
{
    private readonly DataTableService _dataTableService;
    private readonly ILogger<StoredProcedureController> _logger;

    public StoredProcedureController(DataTableService dataTableService, ILogger<StoredProcedureController> logger)
    {
        _dataTableService = dataTableService;
        _logger = logger;
    }


    [HttpPost("execute")]
    public ActionResult<object> ExecuteStoredProcedure()
    {
        try
        {
            string procedureName = "getdata";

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
            _logger.LogError(ex, "Error executing stored procedure: {ProcedureName}", "getdata");
            return StatusCode(500, new { Error = "Failed to execute stored procedure", Details = ex.Message });
        }
    }


    [HttpPost("execute/with-parameters")]
    public ActionResult<object> ExecuteStoredProcedureWithParameters([FromForm] string procedureName, [FromForm] string? param1 = null, [FromForm] string? param2 = null, [FromForm] string? param3 = null, [FromForm] string? param4 = null, [FromForm] string? param5 = null)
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
            _logger.LogError(ex, "Error executing stored procedure with parameters: {ProcedureName}", procedureName);
            return StatusCode(500, new { Error = "Failed to execute stored procedure", Details = ex.Message });
        }
    }

    [HttpPost("execute/with-output")]
    public ActionResult<object> ExecuteStoredProcedureWithOutput([FromForm] string procedureName, [FromForm] string? param1 = null, [FromForm] string? param2 = null, [FromForm] string? param3 = null, [FromForm] string? param4 = null, [FromForm] string? param5 = null)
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
                InputParameters = new { param1, param2, param3, param4, param5 },
                OutputParameters = new { },
                RowCount = dataTable.Rows.Count,
                ColumnCount = dataTable.Columns.Count,
                Data = dataTable.ToJson()
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing stored procedure with output: {ProcedureName}", procedureName);
            return StatusCode(500, new { Error = "Failed to execute stored procedure", Details = ex.Message });
        }
    }

    [HttpPost("execute/multiple-results")]
    public ActionResult<object> ExecuteStoredProcedureMultipleResults([FromForm] string procedureName, [FromForm] string? param1 = null, [FromForm] string? param2 = null, [FromForm] string? param3 = null, [FromForm] string? param4 = null, [FromForm] string? param5 = null)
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

            // Use ExecuteQueryDataSet for multiple result sets
            var query = $"CALL {procedureName}({string.Join(", ", parameters.Select(p => $"@{p.ParameterName}"))})";
            var dataSet = DataTableUtils.ExecuteQueryDataSet(
                _dataTableService.GetConnectionString(),
                query,
                parameters.ToArray()
            );

            var result = new
            {
                ProcedureName = procedureName,
                Parameters = new { param1, param2, param3, param4, param5 },
                TableCount = dataSet.Tables.Count,
                Tables = dataSet.Tables.Cast<DataTable>().Select(table => new
                {
                    TableName = table.TableName,
                    RowCount = table.Rows.Count,
                    ColumnCount = table.Columns.Count,
                    Data = table.ToJson()
                }).ToList()
            };

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing stored procedure with multiple results: {ProcedureName}", procedureName);
            return StatusCode(500, new { Error = "Failed to execute stored procedure", Details = ex.Message });
        }
    }

    [HttpPost("execute/as-objects")]
    public ActionResult<object> ExecuteStoredProcedureAsObjects([FromForm] string procedureName, [FromForm] string? param1 = null, [FromForm] string? param2 = null, [FromForm] string? param3 = null, [FromForm] string? param4 = null, [FromForm] string? param5 = null)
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

            // Convert to generic objects
            var objects = dataTable.Rows.Cast<DataRow>().Select(row =>
                dataTable.Columns.Cast<DataColumn>().ToDictionary(
                    col => col.ColumnName,
                    col => row[col] == DBNull.Value ? null : row[col]
                )).ToList();

            return Ok(new
            {
                ProcedureName = procedureName,
                Parameters = new { param1, param2, param3, param4, param5 },
                ObjectCount = objects.Count,
                Objects = objects
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing stored procedure as objects: {ProcedureName}", procedureName);
            return StatusCode(500, new { Error = "Failed to execute stored procedure", Details = ex.Message });
        }
    }

    [HttpPost("execute/export-json")]
    public ActionResult<string> ExecuteStoredProcedureExportJson([FromForm] string procedureName, [FromForm] string? param1 = null, [FromForm] string? param2 = null, [FromForm] string? param3 = null, [FromForm] string? param4 = null, [FromForm] string? param5 = null)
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

            var dataTable = _dataTableService.ExecuteStoredProcedure(procedureName, parameters.ToArray());

            // Export to JSON with schema
            var jsonResult = dataTable.ToJson(true);
            return Ok(jsonResult);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing stored procedure for JSON export: {ProcedureName}", procedureName);
            return StatusCode(500, "Failed to execute stored procedure");
        }
    }




}

