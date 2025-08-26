using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using ClosedXML.Excel;
using System.Data;
using System.Reflection;
using ChildApp_BRD.Interfaces;
using ChildApp_BRD.DTOs;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ChildApp_BRD.Controllers.Mvc
{
    /// <summary>
    /// Enhanced Base controller with comprehensive functionality for MVC and API controllers
    /// </summary>
    [Authorize]
    public class BaseController : Controller
    {
        protected readonly ILogger<BaseController>? _logger;
        protected readonly IMenuService? _menuService;
        protected readonly IRoleService? _roleService;

        public BaseController()
        {
            // Logger will be injected by derived controllers
        }
    // ...existing code...

        public BaseController(ILogger<BaseController> logger)
        {
            _logger = logger;
        }

        public BaseController(ILogger<BaseController> logger, IMenuService menuService)
        {
            _logger = logger;
            _menuService = menuService;
        }

        public BaseController(ILogger<BaseController> logger, IMenuService menuService, IRoleService roleService)
        {
            _logger = logger;
            _menuService = menuService;
            _roleService = roleService;
        }

        /// <summary>
        /// Called after the action method is executed, before the action result.
        /// Used to load menu data for all authenticated requests.
        /// </summary>
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // Get search and isActive from query string if present
            string? search = null;
            bool? isActive = null;
            if (context.HttpContext.Request.Query.ContainsKey("search"))
                search = context.HttpContext.Request.Query["search"].ToString();
            if (context.HttpContext.Request.Query.ContainsKey("isActive"))
            {
                var isActiveStr = context.HttpContext.Request.Query["isActive"].ToString();
                if (bool.TryParse(isActiveStr, out var isActiveVal))
                    isActive = isActiveVal;
            }

            // Bind menu bar and stats for authenticated users (except for API calls and AJAX requests)
            if (User?.Identity?.IsAuthenticated == true && 
                !IsApiRequest() && 
                !IsAjaxRequest())
            {
                if (_menuService == null) {
                    ViewBag.UserMenus = new List<MenuDto>();
                } else {
                    var userId = GetCurrentUserId();
                    var allMenus = await _menuService.GetHierarchicalMenusAsync(userId);

                    if (!string.IsNullOrEmpty(search))
                    {
                        allMenus = allMenus.Where(m =>
                            m.MenuName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                            (m.MenuUrl != null && m.MenuUrl.Contains(search, StringComparison.OrdinalIgnoreCase)) ||
                            m.SubMenus.Any(sub => sub.MenuName.Contains(search, StringComparison.OrdinalIgnoreCase))
                        ).ToList();
                    }

                    if (isActive.HasValue)
                    {
                        allMenus = allMenus.Where(m => m.IsActive == isActive.Value).ToList();
                    }

                    ViewBag.UserMenus = allMenus;
                    ViewBag.Search = search;
                    ViewBag.IsActive = isActive;
                    ViewBag.TotalMenus = allMenus.Count;
                    ViewBag.ActiveMenus = allMenus.Count(m => m.IsActive);
                    ViewBag.InactiveMenus = allMenus.Count(m => !m.IsActive);

                    // Optionally, generate breadcrumbs if needed
                    var breadcrumbs = GenerateBreadcrumbs(allMenus);
                    ViewBag.Breadcrumbs = breadcrumbs;
                    _logger?.LogDebug("Loaded {MenuCount} menus for user {UserId}", allMenus.Count, userId);
                    _logger?.LogDebug("Generated {BreadcrumbCount} breadcrumbs for path {Path}", breadcrumbs.Count, Request.Path);
                }
            }

            // Execute the action
            await next();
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

        #region Role Service Helpers

        /// <summary>
        /// Get all active roles for dropdowns and selection
        /// </summary>
        protected async Task<List<RoleDto>> GetAllRolesAsync()
        {
            if (_roleService == null)
                return new List<RoleDto>();

            try
            {
                return await _roleService.GetAllRolesAsync();
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error retrieving roles");
                return new List<RoleDto>();
            }
        }

        /// <summary>
        /// Set roles in ViewBag for views
        /// </summary>
        protected async Task SetRolesViewBagAsync()
        {
            ViewBag.Roles = await GetAllRolesAsync();
        }

        #endregion

        #region Breadcrumb Helpers

        /// <summary>
        /// Set custom breadcrumbs for specific pages
        /// </summary>
        protected void SetBreadcrumbs(List<BreadcrumbItem> breadcrumbs)
        {
            ViewBag.Breadcrumbs = breadcrumbs;
        }

        /// <summary>
        /// Create simple breadcrumb structure for common CRUD operations
        /// </summary>
        protected List<BreadcrumbItem> CreateCrudBreadcrumbs(string entityName, string action, string? entityId = null)
        {
            var breadcrumbs = new List<BreadcrumbItem>
            {
                new BreadcrumbItem { Name = "Dashboard", Url = Url.Action("Index", "Home") ?? "", Icon = "bi bi-house", IsActive = false }
            };

            // Add entity management page
            string managementName = $"{entityName} Management";
            string indexUrl = Url.Action("Index", entityName + "s") ?? "";
            
            switch (action.ToLower())
            {
                case "index":
                    breadcrumbs.Add(new BreadcrumbItem { Name = managementName, Url = "", IsActive = true });
                    break;
                case "create":
                    breadcrumbs.Add(new BreadcrumbItem { Name = managementName, Url = indexUrl, IsActive = false });
                    breadcrumbs.Add(new BreadcrumbItem { Name = $"Create {entityName}", Url = "", IsActive = true });
                    break;
                case "edit":
                    breadcrumbs.Add(new BreadcrumbItem { Name = managementName, Url = indexUrl, IsActive = false });
                    breadcrumbs.Add(new BreadcrumbItem { Name = $"Edit {entityName}", Url = "", IsActive = true });
                    break;
                case "details":
                    breadcrumbs.Add(new BreadcrumbItem { Name = managementName, Url = indexUrl, IsActive = false });
                    breadcrumbs.Add(new BreadcrumbItem { Name = $"{entityName} Details", Url = "", IsActive = true });
                    break;
                case "delete":
                    breadcrumbs.Add(new BreadcrumbItem { Name = managementName, Url = indexUrl, IsActive = false });
                    breadcrumbs.Add(new BreadcrumbItem { Name = $"Delete {entityName}", Url = "", IsActive = true });
                    break;
                default:
                    breadcrumbs.Add(new BreadcrumbItem { Name = managementName, Url = "", IsActive = true });
                    break;
            }

            return breadcrumbs;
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

        /// <summary>
        /// Generate breadcrumb navigation based on current path and user menus
        /// </summary>
        protected List<BreadcrumbItem> GenerateBreadcrumbs(List<MenuDto> userMenus)
        {
            var breadcrumbs = new List<BreadcrumbItem>();
            var currentPath = Request.Path.Value?.ToLower() ?? "";
            
            _logger?.LogDebug("Generating breadcrumbs for path: {Path}", currentPath);
            
            // Always add Home as first breadcrumb
            breadcrumbs.Add(new BreadcrumbItem 
            { 
                Name = "Home", 
                Url = "/", 
                Icon = "bi bi-house",
                IsActive = currentPath == "/" || currentPath == "/home" || currentPath == "/home/index"
            });

            // Find matching menu for current path
            var currentMenu = FindMenuByPath(userMenus, currentPath);
            if (currentMenu != null)
            {
                _logger?.LogDebug("Found matching menu: {MenuName} for path: {Path}", currentMenu.MenuName, currentPath);
                
                // Add parent menus to breadcrumb
                var parentMenus = GetParentMenus(userMenus, currentMenu);
                foreach (var parent in parentMenus)
                {
                    breadcrumbs.Add(new BreadcrumbItem
                    {
                        Name = parent.MenuName,
                        Url = parent.MenuUrl ?? "#",
                        Icon = parent.MenuIcon,
                        IsActive = false
                    });
                }

                // Add current menu
                breadcrumbs.Add(new BreadcrumbItem
                {
                    Name = currentMenu.MenuName,
                    Url = currentMenu.MenuUrl ?? "#",
                    Icon = currentMenu.MenuIcon,
                    IsActive = true
                });
            }
            else
            {
                _logger?.LogDebug("No menu match found for path: {Path}, generating from URL", currentPath);
                
                // If no menu match found, try to generate breadcrumb from URL
                GenerateBreadcrumbFromUrl(breadcrumbs, currentPath);
            }

            _logger?.LogDebug("Generated {Count} breadcrumb items", breadcrumbs.Count);
            return breadcrumbs;
        }

        /// <summary>
        /// Find menu item by path
        /// </summary>
        private MenuDto? FindMenuByPath(List<MenuDto> menus, string path)
        {
            foreach (var menu in menus)
            {
                if (!string.IsNullOrEmpty(menu.MenuUrl) && 
                    path.StartsWith(menu.MenuUrl.ToLower()))
                {
                    return menu;
                }

                if (menu.SubMenus?.Any() == true)
                {
                    var subMenu = FindMenuByPath(menu.SubMenus, path);
                    if (subMenu != null) return subMenu;
                }
            }
            return null;
        }

        /// <summary>
        /// Get parent menus for a given menu item
        /// </summary>
        private List<MenuDto> GetParentMenus(List<MenuDto> allMenus, MenuDto targetMenu)
        {
            var parents = new List<MenuDto>();
            
            foreach (var menu in allMenus)
            {
                if (menu.SubMenus?.Any(sub => sub.MenuId == targetMenu.MenuId) == true)
                {
                    // Found parent menu
                    parents.Insert(0, menu);
                    
                    // Check for grandparent
                    var grandParents = GetParentMenus(allMenus, menu);
                    parents.InsertRange(0, grandParents);
                    break;
                }
            }
            
            return parents;
        }

        /// <summary>
        /// Generate breadcrumb from URL when no menu match is found
        /// </summary>
        private void GenerateBreadcrumbFromUrl(List<BreadcrumbItem> breadcrumbs, string path)
        {
            var segments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
            var currentPath = "";

            foreach (var segment in segments)
            {
                currentPath += "/" + segment;
                var name = segment.Replace("Mvc", "").Replace("mvc", "");
                
                // Capitalize first letter
                if (!string.IsNullOrEmpty(name))
                {
                    name = char.ToUpper(name[0]) + name.Substring(1);
                }

                breadcrumbs.Add(new BreadcrumbItem
                {
                    Name = name,
                    Url = currentPath,
                    Icon = GetIconForController(segment),
                    IsActive = currentPath.Equals(path, StringComparison.OrdinalIgnoreCase)
                });
            }
        }

        /// <summary>
        /// Get appropriate icon for controller
        /// </summary>
        private string GetIconForController(string controller)
        {
            return controller.ToLower() switch
            {
                "role" or "rolemvc" => "bi bi-people",
                "menu" or "menumvc" => "bi bi-list",
                "user" or "usermvc" => "bi bi-person",
                "home" => "bi bi-house",
                "tblcomman" => "bi bi-table",
                _ => "bi bi-folder"
            };
        }

        #endregion
    }

    /// <summary>
    /// Breadcrumb item model
    /// </summary>
    public class BreadcrumbItem
    {
        public string Name { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string? Icon { get; set; }
        public bool IsActive { get; set; }
    }
}
