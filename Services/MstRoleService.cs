using AutoMapper;
using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using ChildCreches.Models;
using Microsoft.Extensions.Logging;

namespace ChildCreches.Services;

/// <summary>
/// Service for Master Role operations
/// </summary>
public class MstRoleservice : IMstRoleservice
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<MstRoleservice> _logger;

    public MstRoleservice(IUnitOfWork unitOfWork, IMapper mapper, ILogger<MstRoleservice> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ApiResponseDto<IEnumerable<MstRoleDto>>> GetAllAsync()
    {
        try
        {
            var roles = await _unitOfWork.Repository<MstRole>().GetAllAsync();
            var roleDtos = _mapper.Map<IEnumerable<MstRoleDto>>(roles);
            return ApiResponseDto<IEnumerable<MstRoleDto>>.SuccessResponse(roleDtos, "Roles retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all roles");
            return ApiResponseDto<IEnumerable<MstRoleDto>>.ErrorResponse("An error occurred while retrieving roles");
        }
    }

    public async Task<ApiResponseDto<MstRoleDto>> GetByIdAsync(int id)
    {
        try
        {
            var role = await _unitOfWork.Repository<MstRole>().GetByIdAsync(id);
            if (role == null)
                return ApiResponseDto<MstRoleDto>.ErrorResponse("Role not found", 404);

            var roleDto = _mapper.Map<MstRoleDto>(role);
            return ApiResponseDto<MstRoleDto>.SuccessResponse(roleDto, "Role retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving role {RoleId}", id);
            return ApiResponseDto<MstRoleDto>.ErrorResponse("An error occurred while retrieving the role");
        }
    }

    public async Task<ApiResponseDto<MstRoleDto>> CreateAsync(CreateMstRoleDto createDto)
    {
        try
        {
            // Check if role name already exists
            if (await IsRoleNameExistsAsync(createDto.RoleName))
            {
                return ApiResponseDto<MstRoleDto>.ErrorResponse("Role name already exists", 400);
            }

            var role = _mapper.Map<MstRole>(createDto);
            await _unitOfWork.Repository<MstRole>().AddAsync(role);
            await _unitOfWork.SaveChangesAsync();

            var roleDto = _mapper.Map<MstRoleDto>(role);
            return ApiResponseDto<MstRoleDto>.SuccessResponse(roleDto, "Role created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating role");
            return ApiResponseDto<MstRoleDto>.ErrorResponse("An error occurred while creating the role");
        }
    }

    public async Task<ApiResponseDto<MstRoleDto>> UpdateAsync(int id, UpdateMstRoleDto updateDto)
    {
        try
        {
            var role = await _unitOfWork.Repository<MstRole>().GetByIdAsync(id);
            if (role == null)
                return ApiResponseDto<MstRoleDto>.ErrorResponse("Role not found", 404);

            // Check if role name already exists (excluding current role)
            if (!string.IsNullOrEmpty(updateDto.RoleName) && 
                await IsRoleNameExistsAsync(updateDto.RoleName, id))
            {
                return ApiResponseDto<MstRoleDto>.ErrorResponse("Role name already exists", 400);
            }

            _mapper.Map(updateDto, role);
            _unitOfWork.Repository<MstRole>().Update(role);
            await _unitOfWork.SaveChangesAsync();

            var roleDto = _mapper.Map<MstRoleDto>(role);
            return ApiResponseDto<MstRoleDto>.SuccessResponse(roleDto, "Role updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating role {RoleId}", id);
            return ApiResponseDto<MstRoleDto>.ErrorResponse("An error occurred while updating the role");
        }
    }

    public async Task<ApiResponseDto<bool>> DeleteAsync(int id)
    {
        try
        {
            var role = await _unitOfWork.Repository<MstRole>().GetByIdAsync(id);
            if (role == null)
                return ApiResponseDto<bool>.ErrorResponse("Role not found", 404);

            _unitOfWork.Repository<MstRole>().Delete(role);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, "Role deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting role {RoleId}", id);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while deleting the role");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<MstRoleDto>>> GetActiveRolesAsync()
    {
        try
        {
            var roles = await _unitOfWork.Repository<MstRole>()
                .GetAllByConditionAsync(r => r.IsActive == true);

            var roleDtos = _mapper.Map<IEnumerable<MstRoleDto>>(roles)
                .OrderBy(r => r.RoleName);

            return ApiResponseDto<IEnumerable<MstRoleDto>>.SuccessResponse(roleDtos, "Active roles retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving active roles");
            return ApiResponseDto<IEnumerable<MstRoleDto>>.ErrorResponse("An error occurred while retrieving roles");
        }
    }

    public async Task<bool> IsRoleNameExistsAsync(string RoleName, int? excludeRoleId = null)
    {
        try
        {
            var existingRole = await _unitOfWork.Repository<MstRole>()
                .GetByConditionAsync(r => r.RoleName == RoleName && 
                                        (excludeRoleId == null || r.RoleId != excludeRoleId));

            return existingRole != null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking if role name exists: {RoleName}", RoleName);
            return false;
        }
    }
}
