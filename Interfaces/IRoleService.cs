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
}
