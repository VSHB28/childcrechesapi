using ChildApp_BRD.DTOs;

namespace ChildApp_BRD.Interfaces
{
    public interface IMenuService
    {
        Task<List<MenuDto>> GetUserMenusAsync(int userId);

        Task<List<MenuDto>> GetUserMenuslist(int userId);
        Task<List<MenuDto>> GetHierarchicalMenusAsync(int userId);
        Task EnsureDefaultMenusExistAsync();
        Task<bool> AddMenuAsync(CreateMenuDto menuDto);
        Task<MenuDto?> GetMenuByIdAsync(int menuId);
        Task<bool> UpdateMenuAsync(UpdateMenuDto menuDto);
        Task<bool> DeleteMenuAsync(int menuId);
        
        // Role-based permission methods
        Task<bool> HasPermissionAsync(int userId, int menuId, string permission);
        Task<bool> IsUserInRoleAsync(int userId, string roleName);
        Task<List<string>> GetUserRolesAsync(int userId);
    }
}
