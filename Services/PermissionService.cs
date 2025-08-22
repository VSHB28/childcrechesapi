using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using ChildApp_BRD.DTOs;
using ChildApp_BRD.Data;

namespace ChildApp_BRD.Services
{
    public interface IPermissionService
    {
        Task<List<UserPermissionDto>> GetUserPermissionsAsync(int userId);
        Task<List<UserMenuPermissionDto>> GetUserMenuPermissionsAsync(int userId);
        Task<bool> HasPermissionAsync(int userId, string menuUrl, string action);
        Task<bool> HasRoleAsync(int userId, string roleName);
        Task<List<RoleDto>> GetUserRolesAsync(int userId);
        Task<Dictionary<string, List<string>>> GetUserRolePermissionsAsync(int userId);
        Task<List<MenuHierarchyDto>> GetAuthorizedMenusAsync(int userId);
        Task<bool> CanAccessMenuAsync(int userId, int menuId, string action = "view");
    }

    public class PermissionService : IPermissionService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<PermissionService> _logger;

        public PermissionService(ApplicationDbContext context, ILogger<PermissionService> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Get all permissions for a user aggregated from their roles
        /// </summary>
        public async Task<List<UserPermissionDto>> GetUserPermissionsAsync(int userId)
        {
            try
            {
                var permissions = await _context.UserRoles
                    .Where(ur => ur.UserId == userId && ur.IsActive == true)
                    .Join(_context.Roles, ur => ur.RoleId, r => r.RoleId, (ur, r) => r)
                    .Where(r => r.IsActive == true)
                    .Join(_context.RoleMenus, r => r.RoleId, rm => rm.RoleId, (r, rm) => new { Role = r, RoleMenu = rm })
                    .Join(_context.Menus, rm => rm.RoleMenu.MenuId, m => m.MenuId, (rm, m) => new UserPermissionDto
                    {
                        UserId = userId,
                        RoleId = rm.Role.RoleId,
                        RoleName = rm.Role.RoleName,
                        MenuId = m.MenuId,
                        MenuName = m.MenuName,
                        MenuUrl = m.MenuUrl,
                        CanView = rm.RoleMenu.CanView,
                        CanCreate = rm.RoleMenu.CanCreate,
                        CanEdit = rm.RoleMenu.CanEdit,
                        CanDelete = rm.RoleMenu.CanDelete
                    })
                    .Where(m => m.MenuUrl != null)
                    .ToListAsync();

                // Handle user-specific overrides if they exist
                var userMenuOverrides = await _context.UserMenus
                    .Where(um => um.UserId == userId)
                    .Join(_context.Menus, um => um.MenuId, m => m.MenuId, (um, m) => new UserPermissionDto
                    {
                        UserId = userId,
                        RoleId = null,
                        RoleName = "User Override",
                        MenuId = m.MenuId,
                        MenuName = m.MenuName,
                        MenuUrl = m.MenuUrl,
                        CanView = um.CanView,
                        CanCreate = um.CanCreate,
                        CanEdit = um.CanEdit,
                        CanDelete = um.CanDelete
                    })
                    .ToListAsync();

                // Merge permissions - user overrides take precedence
                var mergedPermissions = new List<UserPermissionDto>();
                var processedMenus = new HashSet<int>();

                // Add user overrides first
                foreach (var userOverride in userMenuOverrides)
                {
                    mergedPermissions.Add(userOverride);
                    processedMenus.Add(userOverride.MenuId);
                }

                // Add role permissions for menus not overridden
                foreach (var rolePermission in permissions.Where(p => !processedMenus.Contains(p.MenuId)))
                {
                    // If multiple roles have permissions for the same menu, combine them (OR logic)
                    var existingPermission = mergedPermissions.FirstOrDefault(mp => mp.MenuId == rolePermission.MenuId);
                    if (existingPermission != null)
                    {
                        existingPermission.CanView = existingPermission.CanView || rolePermission.CanView;
                        existingPermission.CanCreate = existingPermission.CanCreate || rolePermission.CanCreate;
                        existingPermission.CanEdit = existingPermission.CanEdit || rolePermission.CanEdit;
                        existingPermission.CanDelete = existingPermission.CanDelete || rolePermission.CanDelete;
                    }
                    else
                    {
                        mergedPermissions.Add(rolePermission);
                        processedMenus.Add(rolePermission.MenuId);
                    }
                }

                return mergedPermissions.OrderBy(p => p.MenuName).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user permissions for userId: {UserId}", userId);
                throw;
            }
        }

        /// <summary>
        /// Get menu permissions for a user in a structured format
        /// </summary>
        public async Task<List<UserMenuPermissionDto>> GetUserMenuPermissionsAsync(int userId)
        {
            try
            {
                var permissions = await GetUserPermissionsAsync(userId);
                
                return permissions.Select(p => new UserMenuPermissionDto
                {
                    MenuId = p.MenuId,
                    MenuName = p.MenuName,
                    MenuUrl = p.MenuUrl,
                    Permissions = new PermissionFlagsDto
                    {
                        CanView = p.CanView,
                        CanCreate = p.CanCreate,
                        CanEdit = p.CanEdit,
                        CanDelete = p.CanDelete
                    }
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting menu permissions for userId: {UserId}", userId);
                throw;
            }
        }

        /// <summary>
        /// Check if user has a specific permission on a menu
        /// </summary>
        public async Task<bool> HasPermissionAsync(int userId, string menuUrl, string action)
        {
            try
            {
                if (string.IsNullOrEmpty(menuUrl) || string.IsNullOrEmpty(action))
                    return false;

                var permissions = await GetUserPermissionsAsync(userId);
                var menuPermission = permissions.FirstOrDefault(p => 
                    string.Equals(p.MenuUrl?.TrimEnd('/'), menuUrl.TrimEnd('/'), StringComparison.OrdinalIgnoreCase));

                if (menuPermission == null)
                    return false;

                return action.ToLower() switch
                {
                    "view" or "read" => menuPermission.CanView,
                    "create" or "add" => menuPermission.CanCreate,
                    "edit" or "update" => menuPermission.CanEdit,
                    "delete" or "remove" => menuPermission.CanDelete,
                    _ => false
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking permission for userId: {UserId}, menuUrl: {MenuUrl}, action: {Action}", 
                    userId, menuUrl, action);
                return false;
            }
        }

        /// <summary>
        /// Check if user has a specific role
        /// </summary>
        public async Task<bool> HasRoleAsync(int userId, string roleName)
        {
            try
            {
                return await _context.UserRoles
                    .Where(ur => ur.UserId == userId && ur.IsActive)
                    .Join(_context.Roles, ur => ur.RoleId, r => r.RoleId, (ur, r) => r)
                    .AnyAsync(r => r.IsActive && string.Equals(r.RoleName, roleName, StringComparison.OrdinalIgnoreCase));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking role for userId: {UserId}, roleName: {RoleName}", userId, roleName);
                return false;
            }
        }

        /// <summary>
        /// Get all roles assigned to a user
        /// </summary>
        public async Task<List<RoleDto>> GetUserRolesAsync(int userId)
        {
            try
            {
                var userRoles = await _context.UserRoles
                    .Where(ur => ur.UserId == userId && ur.IsActive == true)
                    .Join(_context.Roles, ur => ur.RoleId, r => r.RoleId, (ur, r) => r)
                    .Where(r => r.IsActive)
                    .ToListAsync();

                return userRoles.Select(r => new RoleDto
                {
                    RoleId = r.RoleId,
                    RoleName = r.RoleName,
                    Description = r.Description,
                    IsActive = r.IsActive,
                    CreatedAt = r.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"),
                    UpdatedAt = r.UpdatedAt.HasValue ? r.UpdatedAt.Value.ToString("yyyy-MM-dd HH:mm:ss") : ""
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user roles for userId: {UserId}", userId);
                throw;
            }
        }

        /// <summary>
        /// Get user's role-based permissions in a dictionary format
        /// </summary>
        public async Task<Dictionary<string, List<string>>> GetUserRolePermissionsAsync(int userId)
        {
            try
            {
                var permissions = await GetUserPermissionsAsync(userId);
                var result = new Dictionary<string, List<string>>();

                foreach (var permission in permissions)
                {
                    if (!result.ContainsKey(permission.MenuUrl ?? ""))
                        result[permission.MenuUrl ?? ""] = new List<string>();

                    var actions = new List<string>();
                    if (permission.CanView) actions.Add("view");
                    if (permission.CanCreate) actions.Add("create");
                    if (permission.CanEdit) actions.Add("edit");
                    if (permission.CanDelete) actions.Add("delete");

                    result[permission.MenuUrl ?? ""].AddRange(actions);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting role permissions for userId: {UserId}", userId);
                throw;
            }
        }

        /// <summary>
        /// Get hierarchical menu structure with user's permissions
        /// </summary>
        public async Task<List<MenuHierarchyDto>> GetAuthorizedMenusAsync(int userId)
        {
            try
            {
                var userPermissions = await GetUserPermissionsAsync(userId);
                var authorizedMenuIds = userPermissions.Where(p => p.CanView).Select(p => p.MenuId).ToHashSet();

                var allMenus = await _context.Menus
                    .Where(m => m.IsActive)
                    .OrderBy(m => m.ParentMenuId ?? 0)
                    .ThenBy(m => m.DisplayOrder)
                    .Select(m => new MenuHierarchyDto
                    {
                        MenuId = m.MenuId,
                        MenuName = m.MenuName,
                        MenuUrl = m.MenuUrl,
                        MenuIcon = m.MenuIcon,
                        DisplayOrder = m.DisplayOrder,
                        ParentMenuId = m.ParentMenuId,
                        IsActive = m.IsActive,
                        Children = new List<MenuHierarchyDto>()
                    })
                    .ToListAsync();

                // Filter authorized menus and build hierarchy
                var authorizedMenus = allMenus.Where(m => authorizedMenuIds.Contains(m.MenuId)).ToList();
                var menuLookup = authorizedMenus.ToDictionary(m => m.MenuId);

                // Build parent-child relationships
                var rootMenus = new List<MenuHierarchyDto>();
                foreach (var menu in authorizedMenus)
                {
                    if (menu.ParentMenuId == null)
                    {
                        rootMenus.Add(menu);
                    }
                    else if (menuLookup.ContainsKey(menu.ParentMenuId.Value))
                    {
                        menuLookup[menu.ParentMenuId.Value].Children.Add(menu);
                    }
                }

                return rootMenus.OrderBy(m => m.DisplayOrder).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting authorized menus for userId: {UserId}", userId);
                throw;
            }
        }

        /// <summary>
        /// Check if user can access a specific menu with an action
        /// </summary>
        public async Task<bool> CanAccessMenuAsync(int userId, int menuId, string action = "view")
        {
            try
            {
                var permissions = await GetUserPermissionsAsync(userId);
                var menuPermission = permissions.FirstOrDefault(p => p.MenuId == menuId);

                if (menuPermission == null)
                    return false;

                return action.ToLower() switch
                {
                    "view" or "read" => menuPermission.CanView,
                    "create" or "add" => menuPermission.CanCreate,
                    "edit" or "update" => menuPermission.CanEdit,
                    "delete" or "remove" => menuPermission.CanDelete,
                    _ => false
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking menu access for userId: {UserId}, menuId: {MenuId}, action: {Action}", 
                    userId, menuId, action);
                return false;
            }
        }
    }
}