using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using ClosedXML.Excel;
using System.Data;
using System.Reflection;

namespace ChildApp_BRD.Controllers
{
    /// <summary>
    /// Enhanced Base controller with comprehensive functionality for MVC and API controllers
    /// </summary>
    [Authorize]
    public class BaseController : Controller
    {
        protected readonly ILogger<BaseController>? _logger;

        public BaseController()
        {
            // Logger will be injected by derived controllers
        }

        public BaseController(ILogger<BaseController> logger)
        {
            _logger = logger;
        }

        #region User Context Helpers

        /// <summary>
        /// Get current authenticated user ID
        /// </summary>
        protected int GetCurrentUserId()
        {
            var userIdClaim = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out var userId) ? userId : 0;
        }

        /// <summary>
        /// Get current authenticated username
        /// </summary>
        protected string GetCurrentUsername()
        {
            return User?.FindFirst(ClaimTypes.Name)?.Value ?? "System";
        }

        /// <summary>
        /// Get current user email
        /// </summary>
        protected string GetCurrentUserEmail()
        {
            return User?.FindFirst(ClaimTypes.Email)?.Value ?? "";
        }

        /// <summary>
        /// Get current user roles
        /// </summary>
        protected List<string> GetCurrentUserRoles()
        {
            return User?.FindAll(ClaimTypes.Role)?.Select(c => c.Value)?.ToList() ?? new List<string>();
        }

        /// <summary>
        /// Check if user is authenticated
        /// </summary>
        protected bool IsUserAuthenticated()
        {
            return User?.Identity?.IsAuthenticated ?? false;
        }

        /// <summary>
        /// Check if user has specific role
        /// </summary>
        protected bool UserHasRole(string role)
        {
            return User?.IsInRole(role) ?? false;
        }

        #endregion

        #region Message Helpers

        /// <summary>
        /// Set success message for display in views
        /// </summary>
        protected void SetSuccessMessage(string message)
        {
            TempData["SuccessMessage"] = message;
        }

        /// <summary>
        /// Set error message for display in views
        /// </summary>
        protected void SetErrorMessage(string message)
        {
            TempData["ErrorMessage"] = message;
        }

        /// <summary>
        /// Set warning message for display in views
        /// </summary>
        protected void SetWarningMessage(string message)
        {
            TempData["WarningMessage"] = message;
        }

        /// <summary>
        /// Set info message for display in views
        /// </summary>
        protected void SetInfoMessage(string message)
        {
            TempData["InfoMessage"] = message;
        }

        #endregion

        #region JSON Response Helpers

        /// <summary>
        /// Return success JSON response for API endpoints
        /// </summary>
        protected IActionResult SuccessResponse(object? data = null, string message = "Operation completed successfully")
        {
            return Json(new
            {
                success = true,
                message = message,
                data = data,
                timestamp = DateTime.UtcNow
            });
        }

        /// <summary>
        /// Return error JSON response for API endpoints
        /// </summary>
        protected IActionResult ErrorResponse(string message = "An error occurred", object? errors = null, int statusCode = 400)
        {
            Response.StatusCode = statusCode;
            return Json(new
            {
                success = false,
                message = message,
                errors = errors,
                timestamp = DateTime.UtcNow
            });
        }

        /// <summary>
        /// Return validation error JSON response
        /// </summary>
        protected IActionResult ValidationErrorResponse(string message = "Validation failed")
        {
            var errors = ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .ToDictionary(
                    kvp => kvp.Key,
                    kvp => kvp.Value?.Errors.Select(e => e.ErrorMessage).ToArray() ?? Array.Empty<string>()
                );

            return ErrorResponse(message, errors, 422);
        }

        /// <summary>
        /// Return paginated JSON response
        /// </summary>
        protected IActionResult PaginatedResponse<T>(IEnumerable<T> data, int totalCount, int page, int pageSize, string message = "Data retrieved successfully")
        {
            return Json(new
            {
                success = true,
                message = message,
                data = data,
                pagination = new
                {
                    currentPage = page,
                    pageSize = pageSize,
                    totalCount = totalCount,
                    totalPages = (int)Math.Ceiling((double)totalCount / pageSize),
                    hasNext = page * pageSize < totalCount,
                    hasPrevious = page > 1
                },
                timestamp = DateTime.UtcNow
            });
        }

        #endregion

        #region Excel Export Helpers

        /// <summary>
        /// Export data to Excel file
        /// </summary>
        protected IActionResult ExportToExcel<T>(IEnumerable<T> data, string fileName, string sheetName = "Sheet1")
        {
            try
            {
                using var workbook = new XLWorkbook();
                var worksheet = workbook.Worksheets.Add(sheetName);

                // Convert data to DataTable
                var dataTable = ConvertToDataTable(data);
                
                // Add data to worksheet
                var table = worksheet.Cell(1, 1).InsertTable(dataTable);
                
                // Auto-fit columns
                worksheet.Columns().AdjustToContents();
                
                // Style the header
                var headerRange = worksheet.Range(1, 1, 1, dataTable.Columns.Count);
                headerRange.Style.Fill.BackgroundColor = XLColor.LightBlue;
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                // Generate file name with timestamp
                var timeStamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                var fullFileName = $"{fileName}_{timeStamp}.xlsx";

                using var stream = new MemoryStream();
                workbook.SaveAs(stream);
                var content = stream.ToArray();

                return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fullFileName);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error exporting data to Excel");
                throw;
            }
        }

        /// <summary>
        /// Convert IEnumerable to DataTable for Excel export
        /// </summary>
        private DataTable ConvertToDataTable<T>(IEnumerable<T> data)
        {
            var dataTable = new DataTable();
            var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            // Create columns
            foreach (var property in properties)
            {
                var columnType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
                dataTable.Columns.Add(property.Name, columnType);
            }

            // Add rows
            foreach (var item in data)
            {
                var row = dataTable.NewRow();
                foreach (var property in properties)
                {
                    row[property.Name] = property.GetValue(item) ?? DBNull.Value;
                }
                dataTable.Rows.Add(row);
            }

            return dataTable;
        }

        #endregion

        #region Exception Handling Helpers

        /// <summary>
        /// Handle and log exceptions consistently
        /// </summary>
        protected IActionResult HandleException(Exception ex, string? customMessage = null)
        {
            var message = customMessage ?? "An unexpected error occurred";
            
            _logger?.LogError(ex, message);

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest" || 
                Request.ContentType?.Contains("application/json") == true)
            {
                return ErrorResponse(message, null, 500);
            }

            SetErrorMessage(message);
            return View("Error");
        }

        /// <summary>
        /// Handle not found results
        /// </summary>
        protected IActionResult HandleNotFound(string message = "Record not found")
        {
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest" || 
                Request.ContentType?.Contains("application/json") == true)
            {
                return ErrorResponse(message, null, 404);
            }

            SetErrorMessage(message);
            return RedirectToAction("Index");
        }

        #endregion

        #region Validation Helpers

        /// <summary>
        /// Check if model state is valid for API requests
        /// </summary>
        protected bool IsValidModel()
        {
            return ModelState.IsValid;
        }

        /// <summary>
        /// Get validation errors as dictionary
        /// </summary>
        protected Dictionary<string, string[]> GetValidationErrors()
        {
            return ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .ToDictionary(
                    kvp => kvp.Key,
                    kvp => kvp.Value?.Errors.Select(e => e.ErrorMessage).ToArray() ?? Array.Empty<string>()
                );
        }

        #endregion

        #region Logging Helpers

        /// <summary>
        /// Log information with user context
        /// </summary>
        protected void LogInfo(string message, params object[] args)
        {
            var contextMessage = $"[User: {GetCurrentUsername()}] {message}";
            _logger?.LogInformation(contextMessage, args);
        }

        /// <summary>
        /// Log warning with user context
        /// </summary>
        protected void LogWarning(string message, params object[] args)
        {
            var contextMessage = $"[User: {GetCurrentUsername()}] {message}";
            _logger?.LogWarning(contextMessage, args);
        }

        /// <summary>
        /// Log error with user context
        /// </summary>
        protected void LogError(Exception ex, string message, params object[] args)
        {
            var contextMessage = $"[User: {GetCurrentUsername()}] {message}";
            _logger?.LogError(ex, contextMessage, args);
        }

        #endregion

        #region Authorization Helpers

        /// <summary>
        /// Check if user can perform action on resource
        /// </summary>
        protected bool CanPerformAction(string action, string? resource = null)
        {
            // Implementation depends on your permission system
            // This is a placeholder for role-based or permission-based authorization
            
            var roles = GetCurrentUserRoles();
            
            // Admin can do everything
            if (roles.Contains("Administrator"))
                return true;

            // Add more sophisticated permission logic here
            // You might want to check against a permissions table

            return false;
        }

        /// <summary>
        /// Ensure user has required role
        /// </summary>
        protected IActionResult? RequireRole(string role)
        {
            if (!UserHasRole(role))
            {
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return ErrorResponse("Insufficient permissions", null, 403);
                }
                return Forbid();
            }
            return null;
        }

        #endregion

        #region Utility Methods

        /// <summary>
        /// Get client IP address
        /// </summary>
        protected string GetClientIpAddress()
        {
            return Request.HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        }

        /// <summary>
        /// Get user agent
        /// </summary>
        protected string GetUserAgent()
        {
            return Request.Headers["User-Agent"].ToString();
        }

        /// <summary>
        /// Check if request is AJAX
        /// </summary>
        protected bool IsAjaxRequest()
        {
            return Request.Headers["X-Requested-With"] == "XMLHttpRequest";
        }

        /// <summary>
        /// Check if request is API call
        /// </summary>
        protected bool IsApiRequest()
        {
            return Request.Path.StartsWithSegments("/api") || 
                   Request.ContentType?.Contains("application/json") == true;
        }

        #endregion
    }
}
