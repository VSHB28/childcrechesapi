using ChildApp_BRD.DTOs;

namespace ChildApp_BRD.Interfaces;

public interface IRoleService
{
    Task<ApiResponseDto<RoleDto>> GetByIdAsync(int id);
    Task<ApiResponseDto<IEnumerable<RoleDto>>> GetAllAsync();
    Task<ApiResponseDto<RoleDto>> CreateAsync(CreateRoleDto createRoleDto);
    Task<ApiResponseDto<RoleDto>> UpdateAsync(int id, UpdateRoleDto updateRoleDto);
    Task<ApiResponseDto<bool>> DeleteAsync(int id);
    Task<ApiResponseDto<IEnumerable<RoleDto>>> GetActiveRolesAsync();
    
    // Role-Menu assignment methods
    Task<ApiResponseDto<RoleMenuAssignmentDto>> GetRoleMenuAssignmentsAsync(int RoleId);
    Task<ApiResponseDto<bool>> AssignMenusToRoleAsync(AssignMenusToRoleDto assignmentDto);
    Task<ApiResponseDto<bool>> UpdateRoleMenuPermissionsAsync(int RoleId, List<MenuAssignmentDto> menuAssignments);
    Task<ApiResponseDto<bool>> RemoveMenuFromRoleAsync(int RoleId, int MenuId);
}
