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

    /// <summary>
    /// Get menu hierarchy for a specific user based on their roles
    /// </summary>
    Task<ApiResponseDto<IEnumerable<MstMenuDto>>> GetMenusByUserIdAsync(int userId);

    /// <summary>
    /// Assign menus to a role
    /// </summary>
    Task<ApiResponseDto<bool>> AssignMenusToRoleAsync(List<CreateRoleMenuDto> assignments, int roleId, decimal userId);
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
    // State operations
    /// <summary>
    /// Get all states
    /// </summary>
    Task<ApiResponseDto<IEnumerable<LocationStateDto>>> GetStatesAsync();

    /// <summary>
    /// Get all states with pagination
    /// </summary>
    Task<ApiResponseDto<PaginatedResponseDto<LocationStateDto>>> GetStatesAsync(PaginationDto pagination);

    /// <summary>
    /// Get state by ID
    /// </summary>
    Task<ApiResponseDto<LocationStateDto>> GetStateByIdAsync(int id);

    /// <summary>
    /// Create new state
    /// </summary>
    Task<ApiResponseDto<LocationStateDto>> CreateStateAsync(CreateLocationStateDto createDto);

    /// <summary>
    /// Update state
    /// </summary>
    Task<ApiResponseDto<LocationStateDto>> UpdateStateAsync(int id, UpdateLocationStateDto updateDto);

    /// <summary>
    /// Delete state
    /// </summary>
    Task<ApiResponseDto<bool>> DeleteStateAsync(int id);

    // District operations
    /// <summary>
    /// Get all districts
    /// </summary>
    Task<ApiResponseDto<IEnumerable<LocationDistrictDto>>> GetDistrictsAsync();

    /// <summary>
    /// Get all districts with pagination
    /// </summary>
    Task<ApiResponseDto<PaginatedResponseDto<LocationDistrictDto>>> GetDistrictsAsync(PaginationDto pagination);

    /// <summary>
    /// Get districts by state ID
    /// </summary>
    Task<ApiResponseDto<IEnumerable<LocationDistrictDto>>> GetDistrictsByStateIdAsync(int stateId);
    
    /// <summary>
    /// Get districts by state ID with pagination
    /// </summary>
    Task<ApiResponseDto<PaginatedResponseDto<LocationDistrictDto>>> GetDistrictsByStateIdAsync(int stateId, PaginationDto pagination);

    /// <summary>
    /// Get district by ID
    /// </summary>
    Task<ApiResponseDto<LocationDistrictDto>> GetDistrictByIdAsync(int id);

    /// <summary>
    /// Create new district
    /// </summary>
    Task<ApiResponseDto<LocationDistrictDto>> CreateDistrictAsync(CreateLocationDistrictDto createDto);

    /// <summary>
    /// Update district
    /// </summary>
    Task<ApiResponseDto<LocationDistrictDto>> UpdateDistrictAsync(int id, UpdateLocationDistrictDto updateDto);

    /// <summary>
    /// Delete district
    /// </summary>
    Task<ApiResponseDto<bool>> DeleteDistrictAsync(int id);

    // Block operations
    /// <summary>
    /// Get all blocks
    /// </summary>
    Task<ApiResponseDto<IEnumerable<LocationBlockDto>>> GetBlocksAsync();

    /// <summary>
    /// Get all blocks with pagination
    /// </summary>
    Task<ApiResponseDto<PaginatedResponseDto<LocationBlockDto>>> GetBlocksAsync(PaginationDto pagination);

    /// <summary>
    /// Get blocks by district ID
    /// </summary>
    Task<ApiResponseDto<IEnumerable<LocationBlockDto>>> GetBlocksByDistrictIdAsync(int districtId);
    
    /// <summary>
    /// Get blocks by district ID with pagination
    /// </summary>
    Task<ApiResponseDto<PaginatedResponseDto<LocationBlockDto>>> GetBlocksByDistrictIdAsync(int districtId, PaginationDto pagination);

    /// <summary>
    /// Get block by ID
    /// </summary>
    Task<ApiResponseDto<LocationBlockDto>> GetBlockByIdAsync(int id);

    /// <summary>
    /// Create new block
    /// </summary>
    Task<ApiResponseDto<LocationBlockDto>> CreateBlockAsync(CreateLocationBlockDto createDto);

    /// <summary>
    /// Update block
    /// </summary>
    Task<ApiResponseDto<LocationBlockDto>> UpdateBlockAsync(int id, UpdateLocationBlockDto updateDto);

    /// <summary>
    /// Delete block
    /// </summary>
    Task<ApiResponseDto<bool>> DeleteBlockAsync(int id);

    // GP operations
    /// <summary>
    /// Get all GPs
    /// </summary>
    Task<ApiResponseDto<IEnumerable<LocationGpDto>>> GetGpsAsync();

    /// <summary>
    /// Get all GPs with pagination
    /// </summary>
    Task<ApiResponseDto<PaginatedResponseDto<LocationGpDto>>> GetGpsAsync(PaginationDto pagination);

    /// <summary>
    /// Get GPs by block ID
    /// </summary>
    Task<ApiResponseDto<IEnumerable<LocationGpDto>>> GetGpsByBlockIdAsync(int blockId);
    
    /// <summary>
    /// Get GPs by block ID with pagination
    /// </summary>
    Task<ApiResponseDto<PaginatedResponseDto<LocationGpDto>>> GetGpsByBlockIdAsync(int blockId, PaginationDto pagination);

    /// <summary>
    /// Get GP by ID
    /// </summary>
    Task<ApiResponseDto<LocationGpDto>> GetGpByIdAsync(int id);

    /// <summary>
    /// Create new GP
    /// </summary>
    Task<ApiResponseDto<LocationGpDto>> CreateGpAsync(CreateLocationGpDto createDto);

    /// <summary>
    /// Update GP
    /// </summary>
    Task<ApiResponseDto<LocationGpDto>> UpdateGpAsync(int id, UpdateLocationGpDto updateDto);

    /// <summary>
    /// Delete GP
    /// </summary>
    Task<ApiResponseDto<bool>> DeleteGpAsync(int id);
}
