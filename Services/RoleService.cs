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

    public async Task<ApiResponseDto<RoleMenuAssignmentDto>> GetRoleMenuAssignmentsAsync(int roleId)
    {
        try
        {
            // Get the role
            var role = await _unitOfWork.Repository<Mstrole>()
                .GetByConditionAsync(r => r.Roleid == roleId);

            if (role == null)
            {
                return ApiResponseDto<RoleMenuAssignmentDto>.ErrorResponse("Role not found", 404);
            }

            // Get all menus
            var allMenus = await _unitOfWork.Repository<Mstmenu>()
                .GetAllAsync();

            // Get current role-menu assignments
            var roleMenus = await _unitOfWork.Repository<Tblrolemenu>()
                .GetAllByConditionAsync(rm => rm.Roleid == roleId);

            var menuPermissions = new List<MenuPermissionDto>();

            foreach (var menu in allMenus)
            {
                var roleMenu = roleMenus.FirstOrDefault(rm => rm.Menuid == menu.Menuid);
                
                menuPermissions.Add(new MenuPermissionDto
                {
                    MenuId = menu.Menuid,
                    MenuName = menu.Menuname,
                    MenuUrl = menu.Menuurl,
                    MenuIcon = menu.Menuicon,
                    DisplayOrder = menu.Displayorder,
                    ParentMenuId = menu.Parentmenuid,
                    IsAssigned = roleMenu != null,
                    CanView = roleMenu?.Canview ?? false,
                    CanCreate = roleMenu?.Cancreate ?? false,
                    CanEdit = roleMenu?.Canedit ?? false,
                    CanDelete = roleMenu?.Candelete ?? false
                });
            }

            var result = new RoleMenuAssignmentDto
            {
                RoleId = roleId,
                RoleName = role.Rolename,
                MenuPermissions = menuPermissions
            };

            return ApiResponseDto<RoleMenuAssignmentDto>.SuccessResponse(result, "Role menu assignments retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving role menu assignments for role ID {RoleId}", roleId);
            return ApiResponseDto<RoleMenuAssignmentDto>.ErrorResponse("An error occurred while retrieving role menu assignments");
        }
    }

    public async Task<ApiResponseDto<bool>> AssignMenusToRoleAsync(AssignMenusToRoleDto assignmentDto)
    {
        try
        {
            // Validate role exists
            var role = await _unitOfWork.Repository<Mstrole>()
                .GetByConditionAsync(r => r.Roleid == assignmentDto.RoleId);

            if (role == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("Role not found", 404);
            }

            // Remove existing assignments for this role
            var existingAssignments = await _unitOfWork.Repository<Tblrolemenu>()
                .GetAllByConditionAsync(rm => rm.Roleid == assignmentDto.RoleId);

            foreach (var existing in existingAssignments)
            {
                _unitOfWork.Repository<Tblrolemenu>().Delete(existing);
            }

            // Add new assignments
            foreach (var menuAssignment in assignmentDto.MenuAssignments)
            {
                // Validate menu exists
                var menu = await _unitOfWork.Repository<Mstmenu>()
                    .GetByConditionAsync(m => m.Menuid == menuAssignment.MenuId);

                if (menu == null)
                {
                    return ApiResponseDto<bool>.ErrorResponse($"Menu with ID {menuAssignment.MenuId} not found", 404);
                }

                var roleMenu = new Tblrolemenu
                {
                    Roleid = assignmentDto.RoleId,
                    Menuid = menuAssignment.MenuId,
                    Canview = menuAssignment.CanView,
                    Cancreate = menuAssignment.CanCreate,
                    Canedit = menuAssignment.CanEdit,
                    Candelete = menuAssignment.CanDelete,
                    Createdat = DateOnly.FromDateTime(DateTime.UtcNow),
                    Createdby = 1 // TODO: Get current user ID
                };

                await _unitOfWork.Repository<Tblrolemenu>().AddAsync(roleMenu);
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

    public async Task<ApiResponseDto<bool>> UpdateRoleMenuPermissionsAsync(int roleId, List<MenuAssignmentDto> menuAssignments)
    {
        try
        {
            // Validate role exists
            var role = await _unitOfWork.Repository<Mstrole>()
                .GetByConditionAsync(r => r.Roleid == roleId);

            if (role == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("Role not found", 404);
            }

            foreach (var menuAssignment in menuAssignments)
            {
                var existingRoleMenu = await _unitOfWork.Repository<Tblrolemenu>()
                    .GetByConditionAsync(rm => rm.Roleid == roleId && rm.Menuid == menuAssignment.MenuId);

                if (existingRoleMenu != null)
                {
                    // Update existing assignment
                    existingRoleMenu.Canview = menuAssignment.CanView;
                    existingRoleMenu.Cancreate = menuAssignment.CanCreate;
                    existingRoleMenu.Canedit = menuAssignment.CanEdit;
                    existingRoleMenu.Candelete = menuAssignment.CanDelete;
                    existingRoleMenu.Updatedat = DateOnly.FromDateTime(DateTime.UtcNow);
                    existingRoleMenu.Updatedby = 1; // TODO: Get current user ID

                    _unitOfWork.Repository<Tblrolemenu>().Update(existingRoleMenu);
                }
                else
                {
                    // Create new assignment
                    var newRoleMenu = new Tblrolemenu
                    {
                        Roleid = roleId,
                        Menuid = menuAssignment.MenuId,
                        Canview = menuAssignment.CanView,
                        Cancreate = menuAssignment.CanCreate,
                        Canedit = menuAssignment.CanEdit,
                        Candelete = menuAssignment.CanDelete,
                        Createdat = DateOnly.FromDateTime(DateTime.UtcNow),
                        Createdby = 1 // TODO: Get current user ID
                    };

                    await _unitOfWork.Repository<Tblrolemenu>().AddAsync(newRoleMenu);
                }
            }

            await _unitOfWork.SaveChangesAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, "Role menu permissions updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating role menu permissions for role ID {RoleId}", roleId);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while updating role menu permissions");
        }
    }

    public async Task<ApiResponseDto<bool>> RemoveMenuFromRoleAsync(int roleId, int menuId)
    {
        try
        {
            var roleMenu = await _unitOfWork.Repository<Tblrolemenu>()
                .GetByConditionAsync(rm => rm.Roleid == roleId && rm.Menuid == menuId);

            if (roleMenu == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("Role menu assignment not found", 404);
            }

            _unitOfWork.Repository<Tblrolemenu>().Delete(roleMenu);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, "Menu removed from role successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing menu ID {MenuId} from role ID {RoleId}", menuId, roleId);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while removing menu from role");
        }
    }
}
