using ChildApp_BRD.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChildApp_BRD.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class DatabaseTestController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<DatabaseTestController> _logger;

        public DatabaseTestController(ApplicationDbContext context, ILogger<DatabaseTestController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet("test-connection")]
        public async Task<IActionResult> TestConnection()
        {
            try
        {
                _logger.LogInformation("Testing database connection...");
                
                // Test basic connection
                var canConnect = await _context.Database.CanConnectAsync();
                
                if (!canConnect)
                {
                    return BadRequest(new { 
                        success = false, 
                        message = "Cannot connect to database",
                        connectionString = _context.Database.GetConnectionString()?.Replace("Password=Sa@123", "Password=***") // Hide password in response
                    });
                }

                // Test a simple query
                var userCount = await _context.Tblusers.CountAsync();
                var roleCount = await _context.Mstroles.CountAsync();
                
                _logger.LogInformation("Database connection successful. Users: {UserCount}, Roles: {RoleCount}", userCount, roleCount);
                
                return Ok(new { 
                    success = true, 
                    message = "Database connection successful",
                    data = new {
                        totalUsers = userCount,
                        totalRoles = roleCount,
                        serverVersion = _context.Database.GetDbConnection().ServerVersion,
                        connectionString = _context.Database.GetConnectionString()?.Replace("Password=Sa@123", "Password=***") // Hide password
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Database connection test failed");
                
                return StatusCode(500, new { 
                    success = false, 
                    message = "Database connection failed",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }

        [HttpGet("list-tables")]
        public async Task<IActionResult> ListTables()
        {
            try
            {
                _logger.LogInformation("Fetching database tables...");
                
                var sql = @"
                    SELECT 
                        table_name 
                    FROM 
                        information_schema.tables 
                    WHERE 
                        table_schema = 'public' 
                        AND table_type = 'BASE TABLE'
                    ORDER BY 
                        table_name;";
                
                using var connection = _context.Database.GetDbConnection();
                await connection.OpenAsync();
                
                using var command = connection.CreateCommand();
                command.CommandText = sql;
                
                var tables = new List<string>();
                using var reader = await command.ExecuteReaderAsync();
                
                while (await reader.ReadAsync())
                {
                    tables.Add(reader.GetString(0));
                }
                
                _logger.LogInformation("Found {Count} tables in database", tables.Count);
                
                return Ok(new { 
                    success = true, 
                    message = "Database tables retrieved successfully",
                    tables = tables
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to list database tables");
                
                return StatusCode(500, new { 
                    success = false, 
                    message = "Failed to list tables",
                    error = ex.Message
                });
            }
        }
    }
}
