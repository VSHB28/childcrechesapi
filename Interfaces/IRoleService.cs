using ChildApp_BRD.DTOs;

namespace ChildApp_BRD.Interfaces
{
    public interface IRoleService
    {
        // Role management
        Task<List<RoleDto>> GetAllRolesAsync();
        Task<RoleDto?> GetRoleByIdAsync(int roleId);
        Task<bool> CreateRoleAsync(CreateRoleDto roleDto);
        Task<bool> UpdateRoleAsync(UpdateRoleDto roleDto);
        Task<bool> DeleteRoleAsync(int roleId);
        
        // Menu-Role assignment
        Task<List<RoleMenuDto>> GetRoleMenusAsync(int roleId);
        Task<bool> AssignMenuToRoleAsync(CreateRoleMenuDto roleMenuDto);
        Task<bool> UpdateRoleMenuPermissionAsync(UpdateRoleMenuDto roleMenuDto);
        Task<bool> RemoveMenuFromRoleAsync(int roleMenuId);
        
        // User-Role assignment
        Task<List<UserRoleDto>> GetUserRolesAsync(int userId);
        Task<bool> AssignRoleToUserAsync(int userId, int roleId);
        Task<bool> RemoveRoleFromUserAsync(int userId, int roleId);
        
        // Bulk operations
        Task<bool> AssignMultipleMenusToRoleAsync(int roleId, List<CreateRoleMenuDto> roleMenus);
        Task<bool> UpdateUserRolesAsync(int userId, List<int> roleIds);
        
        // Permission checking
        Task<bool> UserHasRoleAsync(int userId, string roleName);
        Task<List<string>> GetUserRoleNamesAsync(int userId);
    }
}
