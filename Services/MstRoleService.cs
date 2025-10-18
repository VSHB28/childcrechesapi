using AutoMapper;
using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using ChildCreches.Data;
using ChildCreches.Models;
using Microsoft.Extensions.Logging;

namespace ChildCreches.Services;

/// <summary>
/// Service for Master Role operations
/// </summary>
public class MstRoleservice : BaseService<MstRole, MstRoleDto, CreateMstRoleDto, UpdateMstRoleDto>, IMstRoleservice
{
    private readonly IUnitOfWork _unitOfWork;

    public MstRoleservice(IUnitOfWork unitOfWork, IMapper mapper, ILogger<MstRoleservice> logger)
        : base(unitOfWork.Repository<MstRole>(), mapper, logger)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponseDto<IEnumerable<MstRoleDto>>> GetAllAsync()
    {
        return await base.GetAllAsync();
    }

    public async Task<ApiResponseDto<MstRoleDto>> GetByIdAsync(int id)
    {
        return await base.GetByIdAsync(id);
    }

    public override async Task<ApiResponseDto<MstRoleDto>> CreateAsync(CreateMstRoleDto createDto)
    {
        try
        {
            // Check if role name already exists
            if (await IsRoleNameExistsAsync(createDto.RoleName))
            {
                return ApiResponseDto<MstRoleDto>.ErrorResponse("Role name already exists", 400);
            }

            var result = await base.CreateAsync(createDto);
            if (result.Success)
            {
                await _unitOfWork.SaveChangesAsync();
            }
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating role");
            return ApiResponseDto<MstRoleDto>.ErrorResponse("An error occurred while creating the role");
        }
    }

    public override async Task<ApiResponseDto<MstRoleDto>> UpdateAsync(int id, UpdateMstRoleDto updateDto)
    {
        try
        {
            // Check if role name already exists (excluding current role)
            if (!string.IsNullOrEmpty(updateDto.RoleName) &&
                await IsRoleNameExistsAsync(updateDto.RoleName, id))
            {
                return ApiResponseDto<MstRoleDto>.ErrorResponse("Role name already exists", 400);
            }

            var result = await base.UpdateAsync(id, updateDto);
            if (result.Success)
            {
                await _unitOfWork.SaveChangesAsync();
            }
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating role {RoleId}", id);
            return ApiResponseDto<MstRoleDto>.ErrorResponse("An error occurred while updating the role");
        }
    }

    public override async Task<ApiResponseDto<bool>> DeleteAsync(int id)
    {
        try
        {
            var result = await base.DeleteAsync(id);
            if (result.Success)
            {
                await _unitOfWork.SaveChangesAsync();
            }
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting role {RoleId}", id);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while deleting the role");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<MstRoleDto>>> GetActiveRolesAsync()
    {
        return await base.FindAsync(r => r.IsActive == true);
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
