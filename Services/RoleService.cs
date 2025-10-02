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
            var role = await _unitOfWork.Repository<MstRole>()
                .GetByConditionAsync(r => r.RoleId == id);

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
            var roles = await _unitOfWork.Repository<MstRole>()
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
            var existingRole = await _unitOfWork.Repository<MstRole>()
                .GetByConditionAsync(r => !string.IsNullOrEmpty(r.RoleName) && 
                                         r.RoleName.ToLower() == createRoleDto.RoleName.ToLower());

            if (existingRole != null)
            {
                return ApiResponseDto<RoleDto>.ErrorResponse("Role name already exists", 400);
            }

            var role = _mapper.Map<MstRole>(createRoleDto);
            
            await _unitOfWork.Repository<MstRole>().AddAsync(role);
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

            var role = await _unitOfWork.Repository<MstRole>()
                .GetByConditionAsync(r => r.RoleId == id);

            if (role == null)
            {
                return ApiResponseDto<RoleDto>.ErrorResponse("Role not found", 404);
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

            _mapper.Map(updateRoleDto, role);
            
            _unitOfWork.Repository<MstRole>().Update(role);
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
            var role = await _unitOfWork.Repository<MstRole>()
                .GetByConditionAsync(r => r.RoleId == id);

            if (role == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("Role not found", 404);
            }

            // Check if role is being used by any users
            var usersWithRole = await _unitOfWork.Repository<TblUser>()
                .GetByConditionAsync(u => u.RoleId == id);

            if (usersWithRole != null)
            {
                return ApiResponseDto<bool>.ErrorResponse("Cannot delete role as it is assigned to users", 400);
            }

            _unitOfWork.Repository<MstRole>().Delete(role);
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
            var roles = await _unitOfWork.Repository<MstRole>()
                .GetAllByConditionAsync(r => r.IsActive == true);

            var roleDtos = _mapper.Map<IEnumerable<RoleDto>>(roles);
            return ApiResponseDto<IEnumerable<RoleDto>>.SuccessResponse(roleDtos, "Active roles retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving active roles");
            return ApiResponseDto<IEnumerable<RoleDto>>.ErrorResponse("An error occurred while retrieving active roles");
        }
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
