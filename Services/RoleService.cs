using AutoMapper;
using Microsoft.Extensions.Logging;
using ChildApp_BRD.DTOs;
using ChildApp_BRD.Interfaces;
using ChildApp_BRD.Models;

namespace ChildApp_BRD.Services;

public class RoleService : IRoleService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<RoleService> _logger;

    public RoleService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<RoleService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ApiResponseDto<RoleDto>> GetByIdAsync(int id)
    {
        try
        {
            var role = await _unitOfWork.Repository<Mstrole>()
                .GetByConditionAsync(r => r.Roleid == id);

            if (role == null)
            {
                return ApiResponseDto<RoleDto>.ErrorResponse("Role not found", 404);
            }

            var roleDto = _mapper.Map<RoleDto>(role);
            return ApiResponseDto<RoleDto>.SuccessResponse(roleDto, "Role retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving role with ID {RoleId}", id);
            return ApiResponseDto<RoleDto>.ErrorResponse("An error occurred while retrieving the role");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<RoleDto>>> GetAllAsync()
    {
        try
        {
            var roles = await _unitOfWork.Repository<Mstrole>()
                .GetAllAsync();

            var roleDtos = _mapper.Map<IEnumerable<RoleDto>>(roles);
            return ApiResponseDto<IEnumerable<RoleDto>>.SuccessResponse(roleDtos, "Roles retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all roles");
            return ApiResponseDto<IEnumerable<RoleDto>>.ErrorResponse("An error occurred while retrieving roles");
        }
    }

    public async Task<ApiResponseDto<RoleDto>> CreateAsync(CreateRoleDto createRoleDto)
    {
        try
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(createRoleDto.RoleName))
            {
                return ApiResponseDto<RoleDto>.ErrorResponse("Role name is required", 400);
            }

            // Check if role name already exists
            var existingRole = await _unitOfWork.Repository<Mstrole>()
                .GetByConditionAsync(r => !string.IsNullOrEmpty(r.Rolename) && 
                                         r.Rolename.ToLower() == createRoleDto.RoleName.ToLower());

            if (existingRole != null)
            {
                return ApiResponseDto<RoleDto>.ErrorResponse("Role name already exists", 400);
            }

            var role = _mapper.Map<Mstrole>(createRoleDto);
            
            await _unitOfWork.Repository<Mstrole>().AddAsync(role);
            await _unitOfWork.SaveChangesAsync();

            var roleDto = _mapper.Map<RoleDto>(role);
            return ApiResponseDto<RoleDto>.SuccessResponse(roleDto, "Role created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating role with name {RoleName}", createRoleDto.RoleName);
            return ApiResponseDto<RoleDto>.ErrorResponse("An error occurred while creating the role");
        }
    }

    public async Task<ApiResponseDto<RoleDto>> UpdateAsync(int id, UpdateRoleDto updateRoleDto)
    {
        try
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(updateRoleDto.RoleName))
            {
                return ApiResponseDto<RoleDto>.ErrorResponse("Role name is required", 400);
            }

            var role = await _unitOfWork.Repository<Mstrole>()
                .GetByConditionAsync(r => r.Roleid == id);

            if (role == null)
            {
                return ApiResponseDto<RoleDto>.ErrorResponse("Role not found", 404);
            }

            // Check if role name already exists (excluding current role)
            var existingRole = await _unitOfWork.Repository<Mstrole>()
                .GetByConditionAsync(r => !string.IsNullOrEmpty(r.Rolename) && 
                                         r.Rolename.ToLower() == updateRoleDto.RoleName.ToLower() && 
                                         r.Roleid != id);

            if (existingRole != null)
            {
                return ApiResponseDto<RoleDto>.ErrorResponse("Role name already exists", 400);
            }

            _mapper.Map(updateRoleDto, role);
            
            _unitOfWork.Repository<Mstrole>().Update(role);
            await _unitOfWork.SaveChangesAsync();

            var roleDto = _mapper.Map<RoleDto>(role);
            return ApiResponseDto<RoleDto>.SuccessResponse(roleDto, "Role updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating role with ID {RoleId}", id);
            return ApiResponseDto<RoleDto>.ErrorResponse("An error occurred while updating the role");
        }
    }

    public async Task<ApiResponseDto<bool>> DeleteAsync(int id)
    {
        try
        {
            var role = await _unitOfWork.Repository<Mstrole>()
                .GetByConditionAsync(r => r.Roleid == id);

            if (role == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("Role not found", 404);
            }

            // Check if role is being used by any users
            var usersWithRole = await _unitOfWork.Repository<Tbluser>()
                .GetByConditionAsync(u => u.Roleid == id);

            if (usersWithRole != null)
            {
                return ApiResponseDto<bool>.ErrorResponse("Cannot delete role as it is assigned to users", 400);
            }

            _unitOfWork.Repository<Mstrole>().Delete(role);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, "Role deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting role with ID {RoleId}", id);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while deleting the role");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<RoleDto>>> GetActiveRolesAsync()
    {
        try
        {
            var roles = await _unitOfWork.Repository<Mstrole>()
                .GetAllByConditionAsync(r => r.Isactive == true);

            var roleDtos = _mapper.Map<IEnumerable<RoleDto>>(roles);
            return ApiResponseDto<IEnumerable<RoleDto>>.SuccessResponse(roleDtos, "Active roles retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving active roles");
            return ApiResponseDto<IEnumerable<RoleDto>>.ErrorResponse("An error occurred while retrieving active roles");
        }
    }
}
