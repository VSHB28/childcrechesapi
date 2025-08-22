using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ChildApp_BRD.Services;
using ChildApp_BRD.DTOs;
using System.Security.Claims;

namespace ChildApp_BRD.Controllers.Api
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PermissionApiController : ControllerBase
    {
        private readonly IPermissionService _permissionService;
        private readonly ILogger<PermissionApiController> _logger;

        public PermissionApiController(IPermissionService permissionService, ILogger<PermissionApiController> logger)
        {
            _permissionService = permissionService;
            _logger = logger;
        }

        /// <summary>
        /// Check if current user has permission for a specific action on a menu
        /// </summary>
        [HttpPost("check")]
        public async Task<ActionResult<PermissionCheckResponse>> CheckPermission([FromBody] PermissionCheckRequest request)
        {
            try
            {
                int? userId = TryGetCurrentUserId();
                if (userId == null)
                    return Unauthorized(new PermissionCheckResponse { IsAuthorized = false, Reason = "User not authenticated" });

                var hasPermission = await _permissionService.HasPermissionAsync(userId.Value, request.MenuUrl, request.Action);
                var userRoles = await _permissionService.GetUserRolesAsync(userId.Value);

                if (!hasPermission)
                    return Forbid();

                return Ok(new PermissionCheckResponse
                {
                    IsAuthorized = hasPermission,
                    Reason = hasPermission ? null : $"User lacks permission to {request.Action} on {request.MenuUrl}",
                    UserRoles = userRoles.Select(r => r.RoleName).ToList()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking permission for {MenuUrl} with action {Action}", 
                    request.MenuUrl, request.Action);
                return StatusCode(500, new PermissionCheckResponse
                {
                    IsAuthorized = false,
                    Reason = "Permission check failed"
                });
            }
        }

        /// <summary>
        /// Check multiple permissions at once
        /// </summary>
        [HttpPost("check-bulk")]
        public async Task<ActionResult<BulkPermissionCheckResponse>> CheckBulkPermissions([FromBody] BulkPermissionCheckRequest request)
        {
            try
            {
                int? userId = TryGetCurrentUserId();
                if (userId == null)
                    return Unauthorized(new BulkPermissionCheckResponse { UserId = 0, Results = new Dictionary<string, bool>(), FailedChecks = request.Permissions.Select(p => p.Identifier ?? $"{p.MenuUrl}:{p.Action}").ToList() });

                var results = new Dictionary<string, bool>();
                var failedChecks = new List<string>();

                foreach (var permission in request.Permissions)
                {
                    try
                    {
                        var hasPermission = await _permissionService.HasPermissionAsync(userId.Value, permission.MenuUrl, permission.Action);
                        var key = permission.Identifier ?? $"{permission.MenuUrl}:{permission.Action}";
                        results[key] = hasPermission;

                        if (!hasPermission)
                        {
                            failedChecks.Add(key);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error checking permission for {MenuUrl}:{Action}", 
                            permission.MenuUrl, permission.Action);
                        var key = permission.Identifier ?? $"{permission.MenuUrl}:{permission.Action}";
                        results[key] = false;
                        failedChecks.Add(key);
                    }
                }

                return Ok(new BulkPermissionCheckResponse
                {
                    UserId = userId.Value,
                    Results = results,
                    FailedChecks = failedChecks
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking bulk permissions for user");
                return StatusCode(500, new BulkPermissionCheckResponse
                {
                    UserId = request.UserId,
                    Results = new Dictionary<string, bool>(),
                    FailedChecks = request.Permissions.Select(p => p.Identifier ?? $"{p.MenuUrl}:{p.Action}").ToList()
                });
            }
        }

        /// <summary>
        /// Get current user's roles
        /// </summary>
        [HttpGet("my-roles")]
        public async Task<ActionResult<List<RoleDto>>> GetMyRoles()
        {
            try
            {
                int? userId = TryGetCurrentUserId();
                if (userId == null)
                    return Unauthorized("User not authenticated");
                var roles = await _permissionService.GetUserRolesAsync(userId.Value);
                return Ok(roles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user roles");
                return StatusCode(500, "Failed to retrieve user roles");
            }
        }

        /// <summary>
        /// Get current user's permissions
        /// </summary>
        [HttpGet("my-permissions")]
        public async Task<ActionResult<List<UserPermissionDto>>> GetMyPermissions()
        {
            try
            {
                int? userId = TryGetCurrentUserId();
                if (userId == null)
                    return Unauthorized("User not authenticated");
                var permissions = await _permissionService.GetUserPermissionsAsync(userId.Value);
                return Ok(permissions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user permissions");
                return StatusCode(500, "Failed to retrieve user permissions");
            }
        }

        /// <summary>
        /// Get current user's menu permissions
        /// </summary>
        [HttpGet("my-menu-permissions")]
        public async Task<ActionResult<List<UserMenuPermissionDto>>> GetMyMenuPermissions()
        {
            try
            {
                int? userId = TryGetCurrentUserId();
                if (userId == null)
                    return Unauthorized("User not authenticated");
                var permissions = await _permissionService.GetUserMenuPermissionsAsync(userId.Value);
                return Ok(permissions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user menu permissions");
                return StatusCode(500, "Failed to retrieve menu permissions");
            }
        }

        /// <summary>
        /// Get current user's authorized navigation menu
        /// </summary>
        [HttpGet("my-navigation")]
        public async Task<ActionResult<List<MenuHierarchyDto>>> GetMyNavigation()
        {
            try
            {
                int? userId = TryGetCurrentUserId();
                if (userId == null)
                    return Unauthorized("User not authenticated");
                var menus = await _permissionService.GetAuthorizedMenusAsync(userId.Value);
                return Ok(menus);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user navigation");
                return StatusCode(500, "Failed to retrieve navigation");
            }
        }

        /// <summary>
        /// Check if current user has a specific role
        /// </summary>
        [HttpGet("has-role/{roleName}")]
        public async Task<ActionResult<bool>> HasRole(string roleName)
        {
            try
            {
                int? userId = TryGetCurrentUserId();
                if (userId == null)
                    return Unauthorized(false);
                var hasRole = await _permissionService.HasRoleAsync(userId.Value, roleName);
                return Ok(hasRole);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking role {RoleName}", roleName);
                return StatusCode(500, false);
            }
        }

        /// <summary>
        /// Check if current user can access a specific menu
        /// </summary>
        [HttpGet("can-access-menu/{menuId:int}")]
        public async Task<ActionResult<bool>> CanAccessMenu(int menuId, [FromQuery] string action = "view")
        {
            try
            {
                int? userId = TryGetCurrentUserId();
                if (userId == null)
                    return Unauthorized(false);
                var canAccess = await _permissionService.CanAccessMenuAsync(userId.Value, menuId, action);
                return Ok(canAccess);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking menu access for menuId {MenuId} with action {Action}", 
                    menuId, action);
                return StatusCode(500, false);
            }
        }

        /// <summary>
        /// Get role permission summary for current user
        /// </summary>
        [HttpGet("summary")]
        public async Task<ActionResult<RolePermissionSummaryDto>> GetPermissionSummary()
        {
            try
            {
                int? userId = TryGetCurrentUserId();
                if (userId == null)
                    return Unauthorized("User not authenticated");
                var roles = await _permissionService.GetUserRolesAsync(userId.Value);
                var menuPermissions = await _permissionService.GetUserMenuPermissionsAsync(userId.Value);
                var urlPermissions = await _permissionService.GetUserRolePermissionsAsync(userId.Value);

                var summary = new RolePermissionSummaryDto
                {
                    UserId = userId.Value,
                    Username = User.Identity?.Name ?? "",
                    Roles = roles,
                    MenuPermissions = menuPermissions,
                    UrlPermissions = urlPermissions
                };

                return Ok(summary);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting permission summary");
                return StatusCode(500, "Failed to retrieve permission summary");
            }
        }

        // Returns userId if found, otherwise null
        private int? TryGetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdClaim, out int userId))
                return userId;
            return null;
        }
    }
}