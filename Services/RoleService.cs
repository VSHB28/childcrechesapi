using AutoMapper;
using Microsoft.Extensions.Logging;
using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using ChildCreches.Data;
using ChildCreches.Models;

namespace ChildCreches.Services;

public class RoleService : BaseService<MstRole, RoleDto, CreateRoleDto, UpdateRoleDto>, IRoleService
{
    private readonly IUnitOfWork _unitOfWork;

    public RoleService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<RoleService> logger)
        : base(unitOfWork.Repository<MstRole>(), mapper, logger)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponseDto<RoleDto>> GetByIdAsync(int id)
    {
        return await base.GetByIdAsync(id);
    }

    public async Task<ApiResponseDto<IEnumerable<RoleDto>>> GetAllAsync()
    {
        return await base.GetAllAsync();
    }

    public override async Task<ApiResponseDto<RoleDto>> CreateAsync(CreateRoleDto createRoleDto)
    {
        try
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(createRoleDto.RoleName))
            {
                return ApiResponseDto<RoleDto>.ErrorResponse("Role name is required", 400);
            }

            // Check if role name already exists
            var existingRole = await _unitOfWork.Repository<MstRole>()
                .GetByConditionAsync(r => !string.IsNullOrEmpty(r.RoleName) &&
                                         r.RoleName.ToLower() == createRoleDto.RoleName.ToLower());

            if (existingRole != null)
            {
                return ApiResponseDto<RoleDto>.ErrorResponse("Role name already exists", 400);
            }

            var result = await base.CreateAsync(createRoleDto);
            if (result.Success)
            {
                await _unitOfWork.SaveChangesAsync();
            }
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating role with name {RoleName}", createRoleDto.RoleName);
            return ApiResponseDto<RoleDto>.ErrorResponse("An error occurred while creating the role");
        }
    }

    public override async Task<ApiResponseDto<RoleDto>> UpdateAsync(int id, UpdateRoleDto updateRoleDto)
    {
        try
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(updateRoleDto.RoleName))
            {
                return ApiResponseDto<RoleDto>.ErrorResponse("Role name is required", 400);
            }

            // Check if role name already exists (excluding current role)
            var existingRole = await _unitOfWork.Repository<MstRole>()
                .GetByConditionAsync(r => !string.IsNullOrEmpty(r.RoleName) &&
                                         r.RoleName.ToLower() == updateRoleDto.RoleName.ToLower() &&
                                         r.RoleId != id);

            if (existingRole != null)
            {
                return ApiResponseDto<RoleDto>.ErrorResponse("Role name already exists", 400);
            }

            var result = await base.UpdateAsync(id, updateRoleDto);
            if (result.Success)
            {
                await _unitOfWork.SaveChangesAsync();
            }
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating role with ID {RoleId}", id);
            return ApiResponseDto<RoleDto>.ErrorResponse("An error occurred while updating the role");
        }
    }

    public override async Task<ApiResponseDto<bool>> DeleteAsync(int id)
    {
        try
        {
            // Check if role is being used by any users
            var usersWithRole = await _unitOfWork.Repository<TblUser>()
                .GetByConditionAsync(u => u.RoleId == id);

            if (usersWithRole != null)
            {
                return ApiResponseDto<bool>.ErrorResponse("Cannot delete role as it is assigned to users", 400);
            }

            var result = await base.DeleteAsync(id);
            if (result.Success)
            {
                await _unitOfWork.SaveChangesAsync();
            }
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting role with ID {RoleId}", id);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while deleting the role");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<RoleDto>>> GetActiveRolesAsync()
    {
        return await base.FindAsync(r => r.IsActive == true);
    }

    public async Task<ApiResponseDto<RoleMenuAssignmentDto>> GetRoleMenuAssignmentsAsync(int RoleId)
    {
        try
        {
            // Get the role
            var role = await _unitOfWork.Repository<MstRole>()
                .GetByConditionAsync(r => r.RoleId == RoleId);

            if (role == null)
            {
                return ApiResponseDto<RoleMenuAssignmentDto>.ErrorResponse("Role not found", 404);
            }

            // Get all menus
            var allMenus = await _unitOfWork.Repository<MstMenu>()
                .GetAllAsync();

            // Get current role-menu assignments
            var roleMenus = await _unitOfWork.Repository<TblRoleMenu>()
                .GetAllByConditionAsync(rm => rm.RoleId == RoleId);

            var menuPermissions = new List<MenuPermissionDto>();

            foreach (var menu in allMenus)
            {
                var roleMenu = roleMenus.FirstOrDefault(rm => rm.MenuId == menu.MenuId);

                menuPermissions.Add(new MenuPermissionDto
                {
                    MenuId = menu.MenuId,
                    MenuName = menu.MenuName,
                    MenuUrl = menu.MenuUrl,
                    MenuIcon = menu.MenuIcon,
                    DisplayOrder = menu.DisplayOrder,
                    ParentMenuId = menu.ParentMenuId,
                    IsAssigned = roleMenu != null,
                    CanView = roleMenu?.CanView ?? false,
                    CanCreate = roleMenu?.CanCreate ?? false,
                    CanEdit = roleMenu?.CanEdit ?? false,
                    CanDelete = roleMenu?.CanDelete ?? false
                });
            }

            var result = new RoleMenuAssignmentDto
            {
                RoleId = RoleId,
                RoleName = role.RoleName,
                MenuPermissions = menuPermissions
            };

            return ApiResponseDto<RoleMenuAssignmentDto>.SuccessResponse(result, "Role menu assignments retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving role menu assignments for role ID {RoleId}", RoleId);
            return ApiResponseDto<RoleMenuAssignmentDto>.ErrorResponse("An error occurred while retrieving role menu assignments");
        }
    }

    public async Task<ApiResponseDto<bool>> AssignMenusToRoleAsync(AssignMenusToRoleDto assignmentDto)
    {
        try
        {
            // Validate role exists
            var role = await _unitOfWork.Repository<MstRole>()
                .GetByConditionAsync(r => r.RoleId == assignmentDto.RoleId);

            if (role == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("Role not found", 404);
            }

            // Remove existing assignments for this role
            var existingAssignments = await _unitOfWork.Repository<TblRoleMenu>()
                .GetAllByConditionAsync(rm => rm.RoleId == assignmentDto.RoleId);

            foreach (var existing in existingAssignments)
            {
                _unitOfWork.Repository<TblRoleMenu>().Delete(existing);
            }

            // Add new assignments
            foreach (var menuAssignment in assignmentDto.MenuAssignments)
            {
                // Validate menu exists
                var menu = await _unitOfWork.Repository<MstMenu>()
                    .GetByConditionAsync(m => m.MenuId == menuAssignment.MenuId);

                if (menu == null)
                {
                    return ApiResponseDto<bool>.ErrorResponse($"Menu with ID {menuAssignment.MenuId} not found", 404);
                }

                var roleMenu = new TblRoleMenu
                {
                    RoleId = assignmentDto.RoleId,
                    MenuId = menuAssignment.MenuId,
                    CanView = menuAssignment.CanView,
                    CanCreate = menuAssignment.CanCreate,
                    CanEdit = menuAssignment.CanEdit,
                    CanDelete = menuAssignment.CanDelete,
                    CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow),
                    Createdby = 1 // TODO: Get current user ID
                };

                await _unitOfWork.Repository<TblRoleMenu>().AddAsync(roleMenu);
            }

            await _unitOfWork.SaveChangesAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, "Menus assigned to role successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error assigning menus to role ID {RoleId}", assignmentDto.RoleId);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while assigning menus to role");
        }
    }

    public async Task<ApiResponseDto<bool>> UpdateRoleMenuPermissionsAsync(int RoleId, List<MenuAssignmentDto> menuAssignments)
    {
        try
        {
            // Validate role exists
            var role = await _unitOfWork.Repository<MstRole>()
                .GetByConditionAsync(r => r.RoleId == RoleId);

            if (role == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("Role not found", 404);
            }

            foreach (var menuAssignment in menuAssignments)
            {
                var existingRoleMenu = await _unitOfWork.Repository<TblRoleMenu>()
                    .GetByConditionAsync(rm => rm.RoleId == RoleId && rm.MenuId == menuAssignment.MenuId);

                if (existingRoleMenu != null)
                {
                    // Update existing assignment
                    existingRoleMenu.CanView = menuAssignment.CanView;
                    existingRoleMenu.CanCreate = menuAssignment.CanCreate;
                    existingRoleMenu.CanEdit = menuAssignment.CanEdit;
                    existingRoleMenu.CanDelete = menuAssignment.CanDelete;
                    existingRoleMenu.UpdatedAt = DateOnly.FromDateTime(DateTime.UtcNow);
                    existingRoleMenu.UpdatedBy = 1; // TODO: Get current user ID

                    _unitOfWork.Repository<TblRoleMenu>().Update(existingRoleMenu);
                }
                else
                {
                    // Create new assignment
                    var newRoleMenu = new TblRoleMenu
                    {
                        RoleId = RoleId,
                        MenuId = menuAssignment.MenuId,
                        CanView = menuAssignment.CanView,
                        CanCreate = menuAssignment.CanCreate,
                        CanEdit = menuAssignment.CanEdit,
                        CanDelete = menuAssignment.CanDelete,
                        CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow),
                        Createdby = 1 // TODO: Get current user ID
                    };

                    await _unitOfWork.Repository<TblRoleMenu>().AddAsync(newRoleMenu);
                }
            }

            await _unitOfWork.SaveChangesAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, "Role menu permissions updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating role menu permissions for role ID {RoleId}", RoleId);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while updating role menu permissions");
        }
    }

    public async Task<ApiResponseDto<bool>> RemoveMenuFromRoleAsync(int RoleId, int MenuId)
    {
        try
        {
            var roleMenu = await _unitOfWork.Repository<TblRoleMenu>()
                .GetByConditionAsync(rm => rm.RoleId == RoleId && rm.MenuId == MenuId);

            if (roleMenu == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("Role menu assignment not found", 404);
            }

            _unitOfWork.Repository<TblRoleMenu>().Delete(roleMenu);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, "Menu removed from role successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing menu ID {MenuId} from role ID {RoleId}", MenuId, RoleId);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while removing menu from role");
        }
    }
}
