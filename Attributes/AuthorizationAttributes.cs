using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ChildApp_BRD.Services;
using System.Security.Claims;

namespace ChildApp_BRD.Attributes
{
    /// <summary>
    /// Custom authorization attribute for menu-based permissions
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
    public class RequirePermissionAttribute : ActionFilterAttribute
    {
        public string MenuUrl { get; set; } = string.Empty;
        public string Action { get; set; } = "view";
        public string? RedirectUrl { get; set; }
        public bool ShowUnauthorizedMessage { get; set; } = true;

        public RequirePermissionAttribute(string menuUrl, string action = "view")
        {
            MenuUrl = menuUrl;
            Action = action;
        }

        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var serviceProvider = context.HttpContext.RequestServices;
            var permissionService = serviceProvider.GetRequiredService<IPermissionService>();
            var logger = serviceProvider.GetRequiredService<ILogger<RequirePermissionAttribute>>();

            try
            {
                // Get user ID from claims
                var userIdClaim = context.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!int.TryParse(userIdClaim, out int userId))
                {
                    await HandleUnauthorized(context, "User not authenticated");
                    return;
                }

                // Check permission
                var hasPermission = await permissionService.HasPermissionAsync(userId, MenuUrl, Action);
                
                if (!hasPermission)
                {
                    logger.LogWarning("User {UserId} attempted to access {MenuUrl} with action {Action} but was denied", 
                        userId, MenuUrl, Action);
                    await HandleUnauthorized(context, $"Access denied: You don't have permission to {Action} this resource");
                    return;
                }

                // User has permission, continue
                await next();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error checking permission for MenuUrl: {MenuUrl}, Action: {Action}", MenuUrl, Action);
                await HandleUnauthorized(context, "Permission check failed");
            }
        }

    private Task HandleUnauthorized(ActionExecutingContext context, string reason)
        {
            if (context.HttpContext.Request.Headers.Accept.ToString().Contains("application/json"))
            {
                // API request
                context.Result = new JsonResult(new { success = false, message = reason })
                {
                    StatusCode = 403
                };
            }
            else
            {
                // Web request
                if (!string.IsNullOrEmpty(RedirectUrl))
                {
                    context.Result = new RedirectResult(RedirectUrl);
                }
                else if (ShowUnauthorizedMessage)
                {
                    context.HttpContext.Items["ErrorMessage"] = reason;
                    context.Result = new RedirectToActionResult("AccessDenied", "Account", null);
                }
            }
            return Task.CompletedTask;
                
            }
        }
    }

    /// <summary>
    /// Custom authorization attribute for role-based access
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
    public class RequireRoleAttribute : ActionFilterAttribute
    {
        public string[] Roles { get; set; }
        public bool RequireAll { get; set; } = false;
        public string? RedirectUrl { get; set; }

        public RequireRoleAttribute(params string[] roles)
        {
            Roles = roles;
        }

        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var serviceProvider = context.HttpContext.RequestServices;
            var permissionService = serviceProvider.GetRequiredService<IPermissionService>();
            var logger = serviceProvider.GetRequiredService<ILogger<RequireRoleAttribute>>();

            try
            {
                // Get user ID from claims
                var userIdClaim = context.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!int.TryParse(userIdClaim, out int userId))
                {
                    await HandleUnauthorized(context, "User not authenticated");
                    return;
                }

                // Check roles
                var userRoles = await permissionService.GetUserRolesAsync(userId);
                var userRoleNames = userRoles.Select(r => r.RoleName).ToHashSet(StringComparer.OrdinalIgnoreCase);

                bool hasAccess;
                if (RequireAll)
                {
                    hasAccess = Roles.All(role => userRoleNames.Contains(role));
                }
                else
                {
                    hasAccess = Roles.Any(role => userRoleNames.Contains(role));
                }

                if (!hasAccess)
                {
                    var requiredRolesStr = string.Join(RequireAll ? " AND " : " OR ", Roles);
                    logger.LogWarning("User {UserId} attempted access but lacks required roles: {RequiredRoles}", 
                        userId, requiredRolesStr);
                    await HandleUnauthorized(context, $"Access denied: Requires role(s): {requiredRolesStr}");
                    return;
                }

                // User has required role(s), continue
                await next();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error checking roles: {Roles}", string.Join(", ", Roles));
                await HandleUnauthorized(context, "Role check failed");
            }
        }

    private Task HandleUnauthorized(ActionExecutingContext context, string reason)
        {
            if (context.HttpContext.Request.Headers.Accept.ToString().Contains("application/json"))
            {
                context.Result = new JsonResult(new { success = false, message = reason })
                {
                    StatusCode = 403
                };
                return Task.CompletedTask;
            }
            else
            {
                if (!string.IsNullOrEmpty(RedirectUrl))
                {
                    context.Result = new RedirectResult(RedirectUrl);
                    return Task.CompletedTask;
                }
                else
                {
                    context.HttpContext.Items["ErrorMessage"] = reason;
                    context.Result = new RedirectToActionResult("AccessDenied", "Account", null);
                    return Task.CompletedTask;
                }
            }
        }
    }