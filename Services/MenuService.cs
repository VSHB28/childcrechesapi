using AutoMapper;
using Microsoft.Extensions.Logging;
using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using ChildCreches.Data;
using ChildCreches.Models;

namespace ChildCreches.Services;

public class MenuService : BaseService<MstMenu, MenuDto, CreateMenuDto, UpdateMenuDto>, IMenuService
{
    private readonly IUnitOfWork _unitOfWork;

    public MenuService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<MenuService> logger)
        : base(unitOfWork.Repository<MstMenu>(), mapper, logger)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponseDto<MenuDto>> GetByIdAsync(int id)
    {
        return await base.GetByIdAsync(id);
    }

    public async Task<ApiResponseDto<IEnumerable<MenuDto>>> GetAllAsync()
    {
        return await base.GetAllAsync();
    }

    public override async Task<ApiResponseDto<MenuDto>> CreateAsync(CreateMenuDto createMenuDto)
    {
        try
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(createMenuDto.MenuName))
            {
                return ApiResponseDto<MenuDto>.ErrorResponse("Menu name is required", 400);
            }

            // Check if menu name already exists
            var existingMenu = await _unitOfWork.Repository<MstMenu>()
                .GetByConditionAsync(m => !string.IsNullOrEmpty(m.MenuName) &&
                                         m.MenuName.ToLower() == createMenuDto.MenuName.ToLower());

            if (existingMenu != null)
            {
                return ApiResponseDto<MenuDto>.ErrorResponse("Menu name already exists", 400);
            }

            // Validate parent menu if specified
            if (createMenuDto.ParentMenuId.HasValue)
            {
                var parentMenu = await _unitOfWork.Repository<MstMenu>()
                    .GetByConditionAsync(m => m.MenuId == createMenuDto.ParentMenuId.Value);

                if (parentMenu == null)
                {
                    return ApiResponseDto<MenuDto>.ErrorResponse("Parent menu not found", 400);
                }
            }

            var result = await base.CreateAsync(createMenuDto);
            if (result.Success)
            {
                await _unitOfWork.SaveChangesAsync();
            }
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating menu with name {MenuName}", createMenuDto.MenuName);
            return ApiResponseDto<MenuDto>.ErrorResponse("An error occurred while creating the menu");
        }
    }

    public override async Task<ApiResponseDto<MenuDto>> UpdateAsync(int id, UpdateMenuDto updateMenuDto)
    {
        try
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(updateMenuDto.MenuName))
            {
                return ApiResponseDto<MenuDto>.ErrorResponse("Menu name is required", 400);
            }

            // Check if menu name already exists (excluding current menu)
            var existingMenu = await _unitOfWork.Repository<MstMenu>()
                .GetByConditionAsync(m => !string.IsNullOrEmpty(m.MenuName) &&
                                         m.MenuName.ToLower() == updateMenuDto.MenuName.ToLower() &&
                                         m.MenuId != id);

            if (existingMenu != null)
            {
                return ApiResponseDto<MenuDto>.ErrorResponse("Menu name already exists", 400);
            }

            // Validate parent menu if specified
            if (updateMenuDto.ParentMenuId.HasValue)
            {
                var parentMenu = await _unitOfWork.Repository<MstMenu>()
                    .GetByConditionAsync(m => m.MenuId == updateMenuDto.ParentMenuId.Value);

                if (parentMenu == null)
                {
                    return ApiResponseDto<MenuDto>.ErrorResponse("Parent menu not found", 400);
                }

                // Prevent circular reference
                if (updateMenuDto.ParentMenuId.Value == id)
                {
                    return ApiResponseDto<MenuDto>.ErrorResponse("Menu cannot be its own parent", 400);
                }
            }

            var result = await base.UpdateAsync(id, updateMenuDto);
            if (result.Success)
            {
                await _unitOfWork.SaveChangesAsync();
            }
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating menu with ID {MenuId}", id);
            return ApiResponseDto<MenuDto>.ErrorResponse("An error occurred while updating the menu");
        }
    }

    public override async Task<ApiResponseDto<bool>> DeleteAsync(int id)
    {
        try
        {
            // Check if menu has child menus
            var childMenus = await _unitOfWork.Repository<MstMenu>()
                .GetByConditionAsync(m => m.ParentMenuId == id);

            if (childMenus != null)
            {
                return ApiResponseDto<bool>.ErrorResponse("Cannot delete menu as it has child menus", 400);
            }

            // Check if menu is being used in role permissions
            var roleMenus = await _unitOfWork.Repository<TblRoleMenu>()
                .GetByConditionAsync(rm => rm.MenuId == id);

            if (roleMenus != null)
            {
                return ApiResponseDto<bool>.ErrorResponse("Cannot delete menu as it is assigned to roles", 400);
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
            _logger.LogError(ex, "Error deleting menu with ID {MenuId}", id);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while deleting the menu");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<MenuDto>>> GetActiveMenusAsync()
    {
        return await base.FindAsync(m => m.IsActive == true);
    }

    public async Task<ApiResponseDto<IEnumerable<MenuDto>>> GetMenusByParentAsync(int? parentId)
    {
        return await base.FindAsync(m => m.ParentMenuId == parentId && m.IsActive == true);
    }

    public async Task<ApiResponseDto<IEnumerable<MenuDto>>> GetMenuHierarchyAsync()
    {
        return await base.FindAsync(m => m.IsActive == true);
    }

    public async Task<ApiResponseDto<IEnumerable<RoleMenuDto>>> GetMenusByRoleIdAsync(int RoleId)
    {
        try
        {
            var roleMenus = await _unitOfWork.Repository<TblRoleMenu>()
                .GetAllByConditionAsync(rm => rm.RoleId == RoleId);

            if (!roleMenus.Any())
            {
                return ApiResponseDto<IEnumerable<RoleMenuDto>>.SuccessResponse(
                    new List<RoleMenuDto>(),
                    "No menus found for this role");
            }

            var menuIds = roleMenus.Select(rm => rm.MenuId).ToList();
            var menus = await _unitOfWork.Repository<MstMenu>()
                .GetAllByConditionAsync(m => menuIds.Contains(m.MenuId) && m.IsActive == true);

            var roleMenuDtos = (from rm in roleMenus
                                join m in menus on rm.MenuId equals m.MenuId
                                select new RoleMenuDto
                                {
                                    MenuId = m.MenuId,
                                    MenuName = m.MenuName,
                                    MenuUrl = m.MenuUrl,
                                    MenuIcon = m.MenuIcon,
                                    DisplayOrder = m.DisplayOrder,
                                    ParentMenuId = m.ParentMenuId,
                                    IsActive = m.IsActive,
                                    CanView = rm.CanView ?? false,
                                    CanCreate = rm.CanCreate ?? false,
                                    CanEdit = rm.CanEdit ?? false,
                                    CanDelete = rm.CanDelete ?? false
                                })
                               .OrderBy(rm => rm.DisplayOrder)
                               .ToList();

            return ApiResponseDto<IEnumerable<RoleMenuDto>>.SuccessResponse(
                roleMenuDtos,
                "Role-based menus retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving menus for role ID {RoleId}", RoleId);
            return ApiResponseDto<IEnumerable<RoleMenuDto>>.ErrorResponse("An error occurred while retrieving role-based menus");
        }
    }
}
