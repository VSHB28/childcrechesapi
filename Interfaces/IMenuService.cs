using ChildCreches.DTOs;

namespace ChildCreches.Interfaces;

public interface IMenuService
{
    Task<ApiResponseDto<MenuDto>> GetByIdAsync(int id);
    Task<ApiResponseDto<IEnumerable<MenuDto>>> GetAllAsync();
    Task<ApiResponseDto<MenuDto>> CreateAsync(CreateMenuDto createMenuDto);
    Task<ApiResponseDto<MenuDto>> UpdateAsync(int id, UpdateMenuDto updateMenuDto);
    Task<ApiResponseDto<bool>> DeleteAsync(int id);
    Task<ApiResponseDto<IEnumerable<MenuDto>>> GetActiveMenusAsync();
    Task<ApiResponseDto<IEnumerable<MenuDto>>> GetMenusByParentAsync(int? parentId);
    Task<ApiResponseDto<IEnumerable<MenuDto>>> GetMenuHierarchyAsync();
    Task<ApiResponseDto<IEnumerable<RoleMenuDto>>> GetMenusByRoleIdAsync(int RoleId);
}
