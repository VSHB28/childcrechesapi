using Microsoft.AspNetCore.Mvc.Rendering;
using ChildApp_BRD.Services;
using ChildApp_BRD.DTOs;
using System.Security.Claims;
using Microsoft.AspNetCore.Html;

namespace ChildApp_BRD.Helpers
{
    public static class PermissionHelper
    {
        /// <summary>
        /// Check if current user has permission for a menu URL and action
        /// </summary>
        public static async Task<bool> HasPermissionAsync(this IHtmlHelper htmlHelper, string menuUrl, string action = "view")
        {
            var httpContext = htmlHelper.ViewContext.HttpContext;
            var permissionService = httpContext.RequestServices.GetRequiredService<IPermissionService>();
            
            var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdClaim, out int userId))
                return false;

            return await permissionService.HasPermissionAsync(userId, menuUrl, action);
        }

        /// <summary>
        /// Check if current user has any of the specified roles
        /// </summary>
        public static async Task<bool> HasRoleAsync(this IHtmlHelper htmlHelper, params string[] roles)
        {
            var httpContext = htmlHelper.ViewContext.HttpContext;
            var permissionService = httpContext.RequestServices.GetRequiredService<IPermissionService>();
            
            var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdClaim, out int userId))
                return false;

            foreach (var role in roles)
            {
                if (await permissionService.HasRoleAsync(userId, role))
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Get action buttons based on user permissions
        /// </summary>
        public static async Task<IHtmlContent> GetActionButtonsAsync(this IHtmlHelper htmlHelper, 
            string menuUrl, object? routeValues = null, string entityName = "item")
        {
            var httpContext = htmlHelper.ViewContext.HttpContext;
            var permissionService = httpContext.RequestServices.GetRequiredService<IPermissionService>();
            
            var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdClaim, out int userId))
                return HtmlString.Empty;

            var permissions = await permissionService.GetUserPermissionsAsync(userId);
            var menuPermission = permissions.FirstOrDefault(p => 
                string.Equals(p.MenuUrl?.TrimEnd('/'), menuUrl.TrimEnd('/'), StringComparison.OrdinalIgnoreCase));

            if (menuPermission == null)
                return HtmlString.Empty;

            var buttons = new List<string>();

            if (menuPermission.CanView)
            {
                buttons.Add($@"<a asp-action=""Details"" class=""btn btn-info btn-sm"" title=""View {entityName}"">
                    <i class=""bi bi-eye""></i> View
                </a>");
            }

            if (menuPermission.CanEdit)
            {
                buttons.Add($@"<a asp-action=""Edit"" class=""btn btn-warning btn-sm"" title=""Edit {entityName}"">
                    <i class=""bi bi-pencil""></i> Edit
                </a>");
            }

            if (menuPermission.CanDelete)
            {
                buttons.Add($@"<a asp-action=""Delete"" class=""btn btn-danger btn-sm"" 
                    title=""Delete {entityName}"" onclick=""return confirm('Are you sure you want to delete this {entityName}?')"">
                    <i class=""bi bi-trash""></i> Delete
                </a>");
            }

            return new HtmlString($@"<div class=""btn-group"" role=""group"">{string.Join(" ", buttons)}</div>");
        }

        /// <summary>
        /// Get user's navigation menu based on permissions
        /// </summary>
        public static async Task<IHtmlContent> GetNavigationMenuAsync(this IHtmlHelper htmlHelper)
        {
            var httpContext = htmlHelper.ViewContext.HttpContext;
            var permissionService = httpContext.RequestServices.GetRequiredService<IPermissionService>();
            
            var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdClaim, out int userId))
                return HtmlString.Empty;

            var menus = await permissionService.GetAuthorizedMenusAsync(userId);
            return RenderMenuHierarchy(htmlHelper, menus);
        }

        private static IHtmlContent RenderMenuHierarchy(IHtmlHelper htmlHelper, List<MenuHierarchyDto> menus)
        {
            if (!menus.Any())
                return HtmlString.Empty;

            var menuHtml = new List<string>();
            
            foreach (var menu in menus.OrderBy(m => m.DisplayOrder))
            {
                if (menu.HasChildren)
                {
                    // Parent menu with children
                    var childrenHtml = RenderMenuHierarchy(htmlHelper, menu.Children);
                    menuHtml.Add($@"
                        <li class=""nav-item dropdown"">
                            <a class=""nav-link dropdown-toggle"" href=""#"" role=""button"" data-bs-toggle=""dropdown"">
                                <i class=""{menu.MenuIcon ?? "bi bi-folder"}""></i> {menu.MenuName}
                            </a>
                            <ul class=""dropdown-menu"">
                                {childrenHtml}
                            </ul>
                        </li>");
                }
                else
                {
                    // Single menu item
                    var activeClass = IsCurrentPage(htmlHelper, menu.MenuUrl) ? " active" : "";
                    menuHtml.Add($@"
                        <li class=""nav-item"">
                            <a class=""nav-link{activeClass}"" href=""{menu.MenuUrl ?? "#"}"">
                                <i class=""{menu.MenuIcon ?? "bi bi-circle"}""></i> {menu.MenuName}
                            </a>
                        </li>");
                }
            }

            return new HtmlString(string.Join("", menuHtml));
        }

        private static bool IsCurrentPage(IHtmlHelper htmlHelper, string? menuUrl)
        {
            if (string.IsNullOrEmpty(menuUrl))
                return false;

            var currentPath = htmlHelper.ViewContext.HttpContext.Request.Path.Value?.TrimEnd('/');
            return string.Equals(currentPath, menuUrl.TrimEnd('/'), StringComparison.OrdinalIgnoreCase);
        }
    }
}