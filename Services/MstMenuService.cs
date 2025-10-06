using AutoMapper;
using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using ChildCreches.Models;
using Microsoft.Extensions.Logging;

namespace ChildCreches.Services;

/// <summary>
/// Service for Master Menu operations
/// </summary>
public class MstMenuservice : IMstMenuservice
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<MstMenuservice> _logger;

    public MstMenuservice(IUnitOfWork unitOfWork, IMapper mapper, ILogger<MstMenuservice> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ApiResponseDto<IEnumerable<MstMenuDto>>> GetAllAsync()
    {
        try
        {
            var menus = await _unitOfWork.Repository<MstMenu>().GetAllAsync();
            var menuDtos = _mapper.Map<IEnumerable<MstMenuDto>>(menus);
            return ApiResponseDto<IEnumerable<MstMenuDto>>.SuccessResponse(menuDtos, "Menus retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all menus");
            return ApiResponseDto<IEnumerable<MstMenuDto>>.ErrorResponse("An error occurred while retrieving menus");
        }
    }

    public async Task<ApiResponseDto<MstMenuDto>> GetByIdAsync(int id)
    {
        try
        {
            var menu = await _unitOfWork.Repository<MstMenu>().GetByIdAsync(id);
            if (menu == null)
                return ApiResponseDto<MstMenuDto>.ErrorResponse("Menu not found", 404);

            var menuDto = _mapper.Map<MstMenuDto>(menu);
            return ApiResponseDto<MstMenuDto>.SuccessResponse(menuDto, "Menu retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving menu {MenuId}", id);
            return ApiResponseDto<MstMenuDto>.ErrorResponse("An error occurred while retrieving the menu");
        }
    }

    public async Task<ApiResponseDto<MstMenuDto>> CreateAsync(CreateMstMenuDto createDto)
    {
        try
        {
            var menu = _mapper.Map<MstMenu>(createDto);
            await _unitOfWork.Repository<MstMenu>().AddAsync(menu);
            await _unitOfWork.SaveChangesAsync();

            var menuDto = _mapper.Map<MstMenuDto>(menu);
            return ApiResponseDto<MstMenuDto>.SuccessResponse(menuDto, "Menu created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating menu");
            return ApiResponseDto<MstMenuDto>.ErrorResponse("An error occurred while creating the menu");
        }
    }

    public async Task<ApiResponseDto<MstMenuDto>> UpdateAsync(int id, UpdateMstMenuDto updateDto)
    {
        try
        {
            var menu = await _unitOfWork.Repository<MstMenu>().GetByIdAsync(id);
            if (menu == null)
                return ApiResponseDto<MstMenuDto>.ErrorResponse("Menu not found", 404);

            _mapper.Map(updateDto, menu);
            _unitOfWork.Repository<MstMenu>().Update(menu);
            await _unitOfWork.SaveChangesAsync();

            var menuDto = _mapper.Map<MstMenuDto>(menu);
            return ApiResponseDto<MstMenuDto>.SuccessResponse(menuDto, "Menu updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating menu {MenuId}", id);
            return ApiResponseDto<MstMenuDto>.ErrorResponse("An error occurred while updating the menu");
        }
    }

    public async Task<ApiResponseDto<bool>> DeleteAsync(int id)
    {
        try
        {
            var menu = await _unitOfWork.Repository<MstMenu>().GetByIdAsync(id);
            if (menu == null)
                return ApiResponseDto<bool>.ErrorResponse("Menu not found", 404);

            _unitOfWork.Repository<MstMenu>().Delete(menu);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, "Menu deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting menu {MenuId}", id);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while deleting the menu");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<MstMenuDto>>> GetActiveMenuHierarchyAsync()
    {
        try
        {
            var menus = await _unitOfWork.Repository<MstMenu>()
                .GetAllByConditionAsync(m => m.IsActive == true);

            var menuDtos = _mapper.Map<IEnumerable<MstMenuDto>>(menus)
                .OrderBy(m => m.DisplayOrder)
                .ThenBy(m => m.MenuName);

            return ApiResponseDto<IEnumerable<MstMenuDto>>.SuccessResponse(menuDtos, "Active menus retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving active menu hierarchy");
            return ApiResponseDto<IEnumerable<MstMenuDto>>.ErrorResponse("An error occurred while retrieving menus");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<MstMenuDto>>> GetMenusByParentIdAsync(int? ParentMenuId)
    {
        try
        {
            var menus = await _unitOfWork.Repository<MstMenu>()
                .GetAllByConditionAsync(m => m.ParentMenuId == ParentMenuId && m.IsActive == true);

            var menuDtos = _mapper.Map<IEnumerable<MstMenuDto>>(menus)
                .OrderBy(m => m.DisplayOrder)
                .ThenBy(m => m.MenuName);

            return ApiResponseDto<IEnumerable<MstMenuDto>>.SuccessResponse(menuDtos, $"Menus for parent {ParentMenuId} retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving menus by parent ID {ParentMenuId}", ParentMenuId);
            return ApiResponseDto<IEnumerable<MstMenuDto>>.ErrorResponse("An error occurred while retrieving menus");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<MstMenuDto>>> GetMenusByRoleIdAsync(int RoleId)
    {
        try
        {
            // Get menus assigned to the specific role with view permissions
            var roleMenus = await _unitOfWork.Repository<TblRoleMenu>()
                .GetAllByConditionAsync(rm => rm.RoleId == RoleId && rm.CanView == true);

            if (!roleMenus.Any())
            {
                return ApiResponseDto<IEnumerable<MstMenuDto>>.SuccessResponse(
                    new List<MstMenuDto>(), "No menus found for this role");
            }

            // Get the menu IDs from role-menu relationships
            var menuIds = roleMenus.Select(rm => rm.MenuId).ToList();

            // Get the actual menu details
            var menus = await _unitOfWork.Repository<MstMenu>()
                .GetAllByConditionAsync(m => menuIds.Contains(m.MenuId) && m.IsActive == true);

            // Order menus
            var orderedMenus = menus.OrderBy(m => m.DisplayOrder)
                                   .ThenBy(m => m.MenuName);

            var menuDtos = _mapper.Map<IEnumerable<MstMenuDto>>(orderedMenus);

            return ApiResponseDto<IEnumerable<MstMenuDto>>.SuccessResponse(menuDtos, "Menus retrieved successfully for role");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving menus by role ID {RoleId}", RoleId);
            return ApiResponseDto<IEnumerable<MstMenuDto>>.ErrorResponse("An error occurred while retrieving menus for role");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<MstMenuDto>>> GetMenusByUserIdAsync(int UserId)
    {
        try
        {
            // Get the user to find their role
            var user = await _unitOfWork.Repository<TblUser>()
                .SingleOrDefaultAsync(u => u.UserId == UserId && u.IsActive == true);

            if (user == null)
            {
                return ApiResponseDto<IEnumerable<MstMenuDto>>.ErrorResponse("User not found or inactive", 404);
            }

            // Get menus for the user's role
            if (user.RoleId is null)
            {
                return ApiResponseDto<IEnumerable<MstMenuDto>>.ErrorResponse("User has no assigned role", 400);
            }

            var RoleId = user.RoleId.Value;
            return await GetMenusByRoleIdAsync(RoleId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving menus by user ID {UserId}", UserId);
            return ApiResponseDto<IEnumerable<MstMenuDto>>.ErrorResponse("An error occurred while retrieving user menus");
        }
    }

    /// <summary>
    /// Assign menus to a role (create/update TblRoleMenu entries)
    /// </summary>
    public async Task<ApiResponseDto<bool>> AssignMenusToRoleAsync(List<CreateRoleMenuDto> assignments, int RoleId, decimal UserId)
    {
        try
        {
            // Remove existing assignments for the role
            var existingRoleMenus = await _unitOfWork.Repository<TblRoleMenu>()
                .GetAllByConditionAsync(rm => rm.RoleId == RoleId);

            foreach (var rm in existingRoleMenus)
            {
                _unitOfWork.Repository<TblRoleMenu>().Delete(rm);
            }

            // Add new assignments
            foreach (var assignment in assignments)
            {
                var newRoleMenu = new TblRoleMenu
                {
                    RoleId = RoleId,
                    MenuId = assignment.MenuId,
                    CanView = assignment.CanView,
                    CanCreate = assignment.CanCreate,
                    CanEdit = assignment.CanEdit,
                    CanDelete = assignment.CanDelete,
                    CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow),
                    Createdby = UserId
                };
                await _unitOfWork.Repository<TblRoleMenu>().AddAsync(newRoleMenu);
            }

            await _unitOfWork.SaveChangesAsync();
            return ApiResponseDto<bool>.SuccessResponse(true, "Menus assigned to role successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error assigning menus to role {RoleId}", RoleId);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while assigning menus to the role");
        }
    }
}
