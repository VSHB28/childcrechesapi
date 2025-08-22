using ChildApp_BRD.Data;
using ChildApp_BRD.Models;
using Microsoft.EntityFrameworkCore;

namespace ChildApp_BRD.Middleware
{
    public class SecurityMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<SecurityMiddleware> _logger;

        public SecurityMiddleware(RequestDelegate next, ILogger<SecurityMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, ApplicationDbContext dbContext)
        {
            // Skip security middleware for certain paths
            if (IsPublicPath(context.Request.Path))
            {
                await _next(context);
                return;
            }

            // Check if user is authenticated
            if (!context.User.Identity?.IsAuthenticated == true)
            {
                await _next(context);
                return;
            }

            // Get user ID from claims
            var userIdClaim = context.User.FindFirst("UserId");
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                await LogUnauthorizedAccess(context, dbContext, "Invalid user ID in token");
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Unauthorized: Invalid token");
                return;
            }

            // Check if user exists and is active
            var user = await dbContext.Users.FindAsync(userId);
            if (user == null || !user.IsActive)
            {
                await LogUnauthorizedAccess(context, dbContext, "User not found or inactive", userId);
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Unauthorized: User account is inactive");
                return;
            }

            // Security Feature: Track session activity for automatic logout
            await TrackSessionActivity(context, userId);

            // Check menu-based permissions for API endpoints
            if (context.Request.Path.StartsWithSegments("/api"))
            {
                var hasPermission = await CheckMenuPermissions(context, dbContext, userId);
                if (!hasPermission)
                {
                    await LogUnauthorizedAccess(context, dbContext, "Insufficient permissions", userId);
                    context.Response.StatusCode = 403;
                    await context.Response.WriteAsync("Forbidden: Insufficient permissions");
                    return;
                }
            }

            await _next(context);
        }

        private bool IsPublicPath(string path)
        {
            var publicPaths = new[]
            {
                "/api/account/login",
                "/api/account/register",
                "/swagger",
                "/health",
                "/"
            };

            return publicPaths.Any(p => path.StartsWith(p, StringComparison.OrdinalIgnoreCase));
        }

        private async Task<bool> CheckMenuPermissions(HttpContext context, ApplicationDbContext dbContext, int userId)
        {
            try
            {
                var path = context.Request.Path.Value?.ToLower();
                var method = context.Request.Method.ToUpper();

                // Map HTTP methods to permission types
                var requiredPermission = method switch
                {
                    "GET" => "CanView",
                    "POST" => "CanCreate",
                    "PUT" or "PATCH" => "CanEdit",
                    "DELETE" => "CanDelete",
                    _ => "CanView"
                };

                // Get user's direct menu permissions
                var userMenuPermissions = await dbContext.UserMenus
                    .Where(um => um.UserId == userId && um.IsActive)
                    .Join(dbContext.Menus, um => um.MenuId, m => m.MenuId, (um, m) => new { um, m })
                    .Where(x => x.m.IsActive && !string.IsNullOrEmpty(x.m.MenuUrl) && path!.Contains(x.m.MenuUrl.ToLower()))
                    .Select(x => new
                    {
                        x.um.CanView,
                        x.um.CanCreate,
                        x.um.CanEdit,
                        x.um.CanDelete
                    })
                    .FirstOrDefaultAsync();

                if (userMenuPermissions != null)
                {
                    return requiredPermission switch
                    {
                        "CanView" => userMenuPermissions.CanView,
                        "CanCreate" => userMenuPermissions.CanCreate,
                        "CanEdit" => userMenuPermissions.CanEdit,
                        "CanDelete" => userMenuPermissions.CanDelete,
                        _ => false
                    };
                }

                // Get user's role-based menu permissions
                var roleMenuPermissions = await dbContext.UserRoles
                    .Where(ur => ur.UserId == userId && ur.IsActive)
                    .Join(dbContext.RoleMenus, ur => ur.RoleId, rm => rm.RoleId, (ur, rm) => rm)
                    .Where(rm => rm.IsActive)
                    .Join(dbContext.Menus, rm => rm.MenuId, m => m.MenuId, (rm, m) => new { rm, m })
                    .Where(x => x.m.IsActive && !string.IsNullOrEmpty(x.m.MenuUrl) && path!.Contains(x.m.MenuUrl.ToLower()))
                    .Select(x => new
                    {
                        x.rm.CanView,
                        x.rm.CanCreate,
                        x.rm.CanEdit,
                        x.rm.CanDelete
                    })
                    .FirstOrDefaultAsync();

                if (roleMenuPermissions != null)
                {
                    return requiredPermission switch
                    {
                        "CanView" => roleMenuPermissions.CanView,
                        "CanCreate" => roleMenuPermissions.CanCreate,
                        "CanEdit" => roleMenuPermissions.CanEdit,
                        "CanDelete" => roleMenuPermissions.CanDelete,
                        _ => false
                    };
                }

                // If no specific permissions found, check if user has admin role
                var isAdmin = await dbContext.UserRoles
                    .Where(ur => ur.UserId == userId && ur.IsActive)
                    .Join(dbContext.Roles, ur => ur.RoleId, r => r.RoleId, (ur, r) => r)
                    .AnyAsync(r => r.RoleName == "Admin" && r.IsActive);

                return isAdmin;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking menu permissions for user {UserId}", userId);
                return false;
            }
        }

        private async Task TrackSessionActivity(HttpContext context, int userId)
        {
            try
            {
                // Update session activity timestamp
                var currentTime = DateTimeOffset.UtcNow.ToString();
                context.Session.SetString("LastActivity", currentTime);
                
                // Check if session has been inactive for too long
                var loginTimeStr = context.Session.GetString("LoginTime");
                if (!string.IsNullOrEmpty(loginTimeStr) && DateTimeOffset.TryParse(loginTimeStr, out var loginTime))
                {
                    var timeSinceLogin = DateTimeOffset.UtcNow - loginTime;
                    if (timeSinceLogin.TotalMinutes > 60) // Force logout after 1 hour regardless of activity
                    {
                        _logger.LogInformation("Force logout for user {UserId} after {Minutes} minutes", userId, timeSinceLogin.TotalMinutes);
                        context.Response.StatusCode = 401;
                        await context.Response.WriteAsync("Session expired");
                        return;
                    }
                }
                
                // Log activity for monitoring (optional, can be disabled in production)
                _logger.LogDebug("Session activity tracked for user {UserId} at {Time}", userId, currentTime);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to track session activity for user {UserId}", userId);
            }
        }

        private async Task LogUnauthorizedAccess(HttpContext context, ApplicationDbContext dbContext, string reason, int? userId = null)
        {
            try
            {
                var exceptionLog = new ExceptionLog
                {
                    UserId = userId,
                    ExceptionType = "UnauthorizedAccess",
                    ExceptionMessage = $"Unauthorized access attempt: {reason}",
                    RequestUrl = context.Request.Path,
                    HttpMethod = context.Request.Method,
                    UserAgent = context.Request.Headers.UserAgent.ToString(),
                    IpAddress = context.Connection.RemoteIpAddress?.ToString(),
                    CreatedAt = DateTime.UtcNow
                };

                dbContext.ExceptionLogs.Add(exceptionLog);
                await dbContext.SaveChangesAsync();

                _logger.LogWarning("Unauthorized access attempt: {Reason} for user {UserId} from {IpAddress}",
                    reason, userId, context.Connection.RemoteIpAddress);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to log unauthorized access attempt");
            }
        }
    }
}
