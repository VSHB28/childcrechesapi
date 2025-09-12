using ChildApp_BRD.DTOs;

namespace ChildApp_BRD.Interfaces;

/// <summary>
/// Interface for Master Menu Service - Handles application menu management
/// </summary>
public interface IMstMenuService
{
    /// <summary>
    /// Get all menus
    /// </summary>
    Task<ApiResponseDto<IEnumerable<MstMenuDto>>> GetAllAsync();

    /// <summary>
    /// Get menu by ID
    /// </summary>
    Task<ApiResponseDto<MstMenuDto>> GetByIdAsync(int id);

    /// <summary>
    /// Create new menu
    /// </summary>
    Task<ApiResponseDto<MstMenuDto>> CreateAsync(CreateMstMenuDto createDto);

    /// <summary>
    /// Update menu
    /// </summary>
    Task<ApiResponseDto<MstMenuDto>> UpdateAsync(int id, UpdateMstMenuDto updateDto);

    /// <summary>
    /// Delete menu
    /// </summary>
    Task<ApiResponseDto<bool>> DeleteAsync(int id);

    /// <summary>
    /// Get all active menus with hierarchy
    /// </summary>
    Task<ApiResponseDto<IEnumerable<MstMenuDto>>> GetActiveMenuHierarchyAsync();

    /// <summary>
    /// Get menus by parent menu ID
    /// </summary>
    Task<ApiResponseDto<IEnumerable<MstMenuDto>>> GetMenusByParentIdAsync(int? parentMenuId);

    /// <summary>
    /// Get menu hierarchy for a specific role
    /// </summary>
    Task<ApiResponseDto<IEnumerable<MstMenuDto>>> GetMenusByRoleIdAsync(int roleId);
}

/// <summary>
/// Interface for Master Role Service - Handles user role management
/// </summary>
public interface IMstRoleService
{
    /// <summary>
    /// Get all roles
    /// </summary>
    Task<ApiResponseDto<IEnumerable<MstRoleDto>>> GetAllAsync();

    /// <summary>
    /// Get role by ID
    /// </summary>
    Task<ApiResponseDto<MstRoleDto>> GetByIdAsync(int id);

    /// <summary>
    /// Create new role
    /// </summary>
    Task<ApiResponseDto<MstRoleDto>> CreateAsync(CreateMstRoleDto createDto);

    /// <summary>
    /// Update role
    /// </summary>
    Task<ApiResponseDto<MstRoleDto>> UpdateAsync(int id, UpdateMstRoleDto updateDto);

    /// <summary>
    /// Delete role
    /// </summary>
    Task<ApiResponseDto<bool>> DeleteAsync(int id);

    /// <summary>
    /// Get all active roles
    /// </summary>
    Task<ApiResponseDto<IEnumerable<MstRoleDto>>> GetActiveRolesAsync();

    /// <summary>
    /// Check if role name already exists
    /// </summary>
    Task<bool> IsRoleNameExistsAsync(string roleName, int? excludeRoleId = null);
}

/// <summary>
/// Interface for Location Service - Handles geographical hierarchy (States, Districts, Blocks, GPs)
/// </summary>
public interface ILocationService
{
    /// <summary>
    /// Get all states
    /// </summary>
    Task<ApiResponseDto<IEnumerable<LocationStateDto>>> GetStatesAsync();

    /// <summary>
    /// Get districts by state ID
    /// </summary>
    Task<ApiResponseDto<IEnumerable<LocationDistrictDto>>> GetDistrictsByStateIdAsync(int stateId);

    /// <summary>
    /// Get blocks by district ID
    /// </summary>
    Task<ApiResponseDto<IEnumerable<LocationBlockDto>>> GetBlocksByDistrictIdAsync(int districtId);

    /// <summary>
    /// Get GPs by block ID
    /// </summary>
    Task<ApiResponseDto<IEnumerable<LocationGpDto>>> GetGpsByBlockIdAsync(int blockId);
}
