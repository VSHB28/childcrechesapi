using ChildApp_BRD.DTOs;
using ChildApp_BRD.Interfaces;
using ChildApp_BRD.Data;
using ChildApp_BRD.Models;
using Microsoft.EntityFrameworkCore;

namespace ChildApp_BRD.Services
{
    public class RoleService : IRoleService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<RoleService> _logger;

        public RoleService(ApplicationDbContext context, ILogger<RoleService> logger)
        {
            _context = context;
            _logger = logger;
        }

        #region Role Management

        public async Task<List<RoleDto>> GetAllRolesAsync()
        {
            try
            {
                var roles = await _context.Roles
                    .Where(r => r.IsActive)
                    .OrderBy(r => r.RoleName)
                    .Select(r => new RoleDto
                    {
                        RoleId = r.RoleId,
                        RoleName = r.RoleName,
                        Description = r.Description,
                        IsActive = r.IsActive,
                        CreatedAt = r.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"),
                        UpdatedAt = r.UpdatedAt.HasValue ? r.UpdatedAt.Value.ToString("yyyy-MM-dd HH:mm:ss") : string.Empty
                    })
                    .ToListAsync();

                return roles;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all roles");
                return new List<RoleDto>();
            }
        }

        public async Task<RoleDto?> GetRoleByIdAsync(int roleId)
        {
            try
            {
                var role = await _context.Roles
                    .Where(r => r.RoleId == roleId)
                    .Select(r => new RoleDto
                    {
                        RoleId = r.RoleId,
                        RoleName = r.RoleName,
                        Description = r.Description,
                        IsActive = r.IsActive,
                        CreatedAt = r.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"),
                        UpdatedAt = r.UpdatedAt.HasValue ? r.UpdatedAt.Value.ToString("yyyy-MM-dd HH:mm:ss") : string.Empty
                    })
                    .FirstOrDefaultAsync();

                return role;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving role with ID: {RoleId}", roleId);
                return null;
            }
        }

        public async Task<bool> CreateRoleAsync(CreateRoleDto roleDto)
        {
            try
            {
                // Check if role name already exists
                var existingRole = await _context.Roles
                    .AnyAsync(r => r.RoleName.ToLower() == roleDto.RoleName.ToLower());

                if (existingRole)
                {
                    _logger.LogWarning("Role name already exists: {RoleName}", roleDto.RoleName);
                    return false;
                }

                var role = new Role
                {
                    RoleName = roleDto.RoleName,
                    Description = roleDto.Description,
                    IsActive = roleDto.IsActive,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Roles.Add(role);
                var result = await _context.SaveChangesAsync();

                _logger.LogInformation("Role created successfully: {RoleName} with ID: {RoleId}", role.RoleName, role.RoleId);
                return result > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating role: {@RoleDto}", roleDto);
                return false;
            }
        }

        public async Task<bool> UpdateRoleAsync(UpdateRoleDto roleDto)
        {
            try
            {
                var role = await _context.Roles.FindAsync(roleDto.RoleId);
                if (role == null)
                {
                    _logger.LogWarning("Role not found for update: {RoleId}", roleDto.RoleId);
                    return false;
                }

                // Check if new role name conflicts with existing roles (excluding current role)
                var nameConflict = await _context.Roles
                    .AnyAsync(r => r.RoleId != roleDto.RoleId && 
                                   r.RoleName.ToLower() == roleDto.RoleName.ToLower());

                if (nameConflict)
                {
                    _logger.LogWarning("Role name already exists for another role: {RoleName}", roleDto.RoleName);
                    return false;
                }

                role.RoleName = roleDto.RoleName;
                role.Description = roleDto.Description;
                role.IsActive = roleDto.IsActive;
                role.UpdatedAt = DateTime.UtcNow;

                var result = await _context.SaveChangesAsync();

                _logger.LogInformation("Role updated successfully: {RoleId}", roleDto.RoleId);
                return result > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating role: {@RoleDto}", roleDto);
                return false;
            }
        }

        public async Task<bool> DeleteRoleAsync(int roleId)
        {
            try
            {
                var role = await _context.Roles.FindAsync(roleId);
                if (role == null)
                {
                    _logger.LogWarning("Role not found for deletion: {RoleId}", roleId);
                    return false;
                }

                // Check if role is assigned to any users
                var hasUsers = await _context.UserRoles.AnyAsync(ur => ur.RoleId == roleId);
                if (hasUsers)
                {
                    _logger.LogWarning("Cannot delete role that is assigned to users: {RoleId}", roleId);
                    return false;
                }

                // Soft delete by setting IsActive to false
                role.IsActive = false;
                role.UpdatedAt = DateTime.UtcNow;

                var result = await _context.SaveChangesAsync();

                _logger.LogInformation("Role deleted successfully: {RoleId}", roleId);
                return result > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting role: {RoleId}", roleId);
                return false;
            }
        }

        #endregion

        #region Menu-Role Assignment

        public async Task<List<RoleMenuDto>> GetRoleMenusAsync(int roleId)
        {
            try
            {
                var roleMenus = await _context.RoleMenus
                    .Where(rm => rm.RoleId == roleId && rm.IsActive)
                    .Include(rm => rm.Menu)
                    .Include(rm => rm.Role)
                    .Select(rm => new RoleMenuDto
                    {
                        RoleMenuId = rm.RoleMenuId,
                        RoleId = rm.RoleId,
                        MenuId = rm.MenuId,
                        CanView = rm.CanView,
                        CanCreate = rm.CanCreate,
                        CanEdit = rm.CanEdit,
                        CanDelete = rm.CanDelete,
                        AssignedAt = rm.AssignedAt.ToString("yyyy-MM-dd HH:mm:ss"),
                        IsActive = rm.IsActive,
                        RoleName = rm.Role.RoleName,
                        MenuName = rm.Menu.MenuName
                    })
                    .ToListAsync();

                return roleMenus;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving role menus for role: {RoleId}", roleId);
                return new List<RoleMenuDto>();
            }
        }

        public async Task<bool> AssignMenuToRoleAsync(CreateRoleMenuDto roleMenuDto)
        {
            try
            {
                // Check if assignment already exists
                var existingAssignment = await _context.RoleMenus
                    .AnyAsync(rm => rm.RoleId == roleMenuDto.RoleId && 
                                    rm.MenuId == roleMenuDto.MenuId && 
                                    rm.IsActive);

                if (existingAssignment)
                {
                    _logger.LogWarning("Menu already assigned to role: RoleId={RoleId}, MenuId={MenuId}", 
                        roleMenuDto.RoleId, roleMenuDto.MenuId);
                    return false;
                }

                var roleMenu = new RoleMenu
                {
                    RoleId = roleMenuDto.RoleId,
                    MenuId = roleMenuDto.MenuId,
                    CanView = roleMenuDto.CanView,
                    CanCreate = roleMenuDto.CanCreate,
                    CanEdit = roleMenuDto.CanEdit,
                    CanDelete = roleMenuDto.CanDelete,
                    AssignedAt = DateTime.UtcNow,
                    IsActive = roleMenuDto.IsActive
                };

                _context.RoleMenus.Add(roleMenu);
                var result = await _context.SaveChangesAsync();

                _logger.LogInformation("Menu assigned to role successfully: RoleId={RoleId}, MenuId={MenuId}", 
                    roleMenuDto.RoleId, roleMenuDto.MenuId);
                return result > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error assigning menu to role: {@RoleMenuDto}", roleMenuDto);
                return false;
            }
        }

        public async Task<bool> UpdateRoleMenuPermissionAsync(UpdateRoleMenuDto roleMenuDto)
        {
            try
            {
                var roleMenu = await _context.RoleMenus.FindAsync(roleMenuDto.RoleMenuId);
                if (roleMenu == null)
                {
                    _logger.LogWarning("Role menu assignment not found for update: {RoleMenuId}", roleMenuDto.RoleMenuId);
                    return false;
                }

                roleMenu.CanView = roleMenuDto.CanView;
                roleMenu.CanCreate = roleMenuDto.CanCreate;
                roleMenu.CanEdit = roleMenuDto.CanEdit;
                roleMenu.CanDelete = roleMenuDto.CanDelete;
                roleMenu.IsActive = roleMenuDto.IsActive;

                var result = await _context.SaveChangesAsync();

                _logger.LogInformation("Role menu permission updated successfully: {RoleMenuId}", roleMenuDto.RoleMenuId);
                return result > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating role menu permission: {@RoleMenuDto}", roleMenuDto);
                return false;
            }
        }

        public async Task<bool> RemoveMenuFromRoleAsync(int roleMenuId)
        {
            try
            {
                var roleMenu = await _context.RoleMenus.FindAsync(roleMenuId);
                if (roleMenu == null)
                {
                    _logger.LogWarning("Role menu assignment not found for removal: {RoleMenuId}", roleMenuId);
                    return false;
                }

                // Soft delete by setting IsActive to false
                roleMenu.IsActive = false;

                var result = await _context.SaveChangesAsync();

                _logger.LogInformation("Menu removed from role successfully: {RoleMenuId}", roleMenuId);
                return result > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing menu from role: {RoleMenuId}", roleMenuId);
                return false;
            }
        }

        #endregion

        #region User-Role Assignment

        public async Task<List<UserRoleDto>> GetUserRolesAsync(int userId)
        {
            try
            {
                var userRoles = await _context.UserRoles
                    .Where(ur => ur.UserId == userId && ur.IsActive)
                    .Include(ur => ur.Role)
                    .Include(ur => ur.User)
                    .Select(ur => new UserRoleDto
                    {
                        UserRoleId = ur.UserRoleId,
                        UserId = ur.UserId,
                        RoleId = ur.RoleId,
                        AssignedAt = ur.AssignedAt.ToString("yyyy-MM-dd HH:mm:ss"),
                        IsActive = ur.IsActive,
                        RoleName = ur.Role.RoleName,
                        Username = ur.User.Username
                    })
                    .ToListAsync();

                return userRoles;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user roles for user: {UserId}", userId);
                return new List<UserRoleDto>();
            }
        }

        public async Task<bool> AssignRoleToUserAsync(int userId, int roleId)
        {
            try
            {
                // Check if assignment already exists
                var existingAssignment = await _context.UserRoles
                    .AnyAsync(ur => ur.UserId == userId && ur.RoleId == roleId && ur.IsActive);

                if (existingAssignment)
                {
                    _logger.LogWarning("Role already assigned to user: UserId={UserId}, RoleId={RoleId}", userId, roleId);
                    return false;
                }

                var userRole = new UserRole
                {
                    UserId = userId,
                    RoleId = roleId,
                    AssignedAt = DateTime.UtcNow,
                    IsActive = true
                };

                _context.UserRoles.Add(userRole);
                var result = await _context.SaveChangesAsync();

                _logger.LogInformation("Role assigned to user successfully: UserId={UserId}, RoleId={RoleId}", userId, roleId);
                return result > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error assigning role to user: UserId={UserId}, RoleId={RoleId}", userId, roleId);
                return false;
            }
        }

        public async Task<bool> RemoveRoleFromUserAsync(int userId, int roleId)
        {
            try
            {
                var userRole = await _context.UserRoles
                    .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == roleId && ur.IsActive);

                if (userRole == null)
                {
                    _logger.LogWarning("User role assignment not found: UserId={UserId}, RoleId={RoleId}", userId, roleId);
                    return false;
                }

                // Soft delete by setting IsActive to false
                userRole.IsActive = false;

                var result = await _context.SaveChangesAsync();

                _logger.LogInformation("Role removed from user successfully: UserId={UserId}, RoleId={RoleId}", userId, roleId);
                return result > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing role from user: UserId={UserId}, RoleId={RoleId}", userId, roleId);
                return false;
            }
        }

        #endregion

        #region Bulk Operations

        public async Task<bool> AssignMultipleMenusToRoleAsync(int roleId, List<CreateRoleMenuDto> roleMenus)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var successCount = 0;
                foreach (var roleMenuDto in roleMenus)
                {
                    roleMenuDto.RoleId = roleId; // Ensure consistent roleId
                    if (await AssignMenuToRoleAsync(roleMenuDto))
                    {
                        successCount++;
                    }
                }

                if (successCount == roleMenus.Count)
                {
                    await transaction.CommitAsync();
                    _logger.LogInformation("All menus assigned to role successfully: RoleId={RoleId}, Count={Count}", roleId, successCount);
                    return true;
                }
                else
                {
                    await transaction.RollbackAsync();
                    _logger.LogWarning("Not all menus could be assigned to role: RoleId={RoleId}, Success={Success}/{Total}", 
                        roleId, successCount, roleMenus.Count);
                    return false;
                }
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error in bulk menu assignment to role: RoleId={RoleId}", roleId);
                return false;
            }
        }

        public async Task<bool> UpdateUserRolesAsync(int userId, List<int> roleIds)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Deactivate all current user roles
                var currentUserRoles = await _context.UserRoles
                    .Where(ur => ur.UserId == userId && ur.IsActive)
                    .ToListAsync();

                foreach (var userRole in currentUserRoles)
                {
                    userRole.IsActive = false;
                }

                // Add new role assignments
                foreach (var roleId in roleIds)
                {
                    var userRole = new UserRole
                    {
                        UserId = userId,
                        RoleId = roleId,
                        AssignedAt = DateTime.UtcNow,
                        IsActive = true
                    };
                    _context.UserRoles.Add(userRole);
                }

                var result = await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                _logger.LogInformation("User roles updated successfully: UserId={UserId}, RoleCount={RoleCount}", userId, roleIds.Count);
                return result > 0;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error updating user roles: UserId={UserId}", userId);
                return false;
            }
        }

        #endregion

        #region Permission Checking

        public async Task<bool> UserHasRoleAsync(int userId, string roleName)
        {
            try
            {
                return await _context.UserRoles
                    .Join(_context.Roles, ur => ur.RoleId, r => r.RoleId, (ur, r) => new { ur, r })
                    .AnyAsync(x => x.ur.UserId == userId && 
                                   x.ur.IsActive && 
                                   x.r.IsActive && 
                                   x.r.RoleName.Equals(roleName, StringComparison.OrdinalIgnoreCase));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if user has role: UserId={UserId}, RoleName={RoleName}", userId, roleName);
                return false;
            }
        }

        public async Task<List<string>> GetUserRoleNamesAsync(int userId)
        {
            try
            {
                return await _context.UserRoles
                    .Where(ur => ur.UserId == userId && ur.IsActive)
                    .Join(_context.Roles, ur => ur.RoleId, r => r.RoleId, (ur, r) => r.RoleName)
                    .Where(roleName => !string.IsNullOrEmpty(roleName))
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user role names: UserId={UserId}", userId);
                return new List<string>();
            }
        }

        #endregion
    }
}
