using AutoMapper;
using Microsoft.Extensions.Logging;
using ChildApp_BRD.DTOs;
using ChildApp_BRD.Interfaces;
using ChildApp_BRD.Models;

namespace ChildApp_BRD.Services;

public class MenuService : IMenuService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<MenuService> _logger;

    public MenuService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<MenuService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ApiResponseDto<MenuDto>> GetByIdAsync(int id)
    {
        try
        {
            var menu = await _unitOfWork.Repository<MstMenu>()
                .GetByConditionAsync(m => m.MenuId == id);

            if (menu == null)
            {
                return ApiResponseDto<MenuDto>.ErrorResponse("Menu not found", 404);
            }

            var menuDto = _mapper.Map<MenuDto>(menu);
            return ApiResponseDto<MenuDto>.SuccessResponse(menuDto, "Menu retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving menu with ID {MenuId}", id);
            return ApiResponseDto<MenuDto>.ErrorResponse("An error occurred while retrieving the menu");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<MenuDto>>> GetAllAsync()
    {
        try
        {
            var menus = await _unitOfWork.Repository<MstMenu>()
                .GetAllAsync();

            var menuDtos = _mapper.Map<IEnumerable<MenuDto>>(menus);
            return ApiResponseDto<IEnumerable<MenuDto>>.SuccessResponse(menuDtos, "Menus retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all menus");
            return ApiResponseDto<IEnumerable<MenuDto>>.ErrorResponse("An error occurred while retrieving menus");
        }
    }

    public async Task<ApiResponseDto<MenuDto>> CreateAsync(CreateMenuDto createMenuDto)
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

            var menu = _mapper.Map<MstMenu>(createMenuDto);
            
            await _unitOfWork.Repository<MstMenu>().AddAsync(menu);
            await _unitOfWork.SaveChangesAsync();

            var menuDto = _mapper.Map<MenuDto>(menu);
            return ApiResponseDto<MenuDto>.SuccessResponse(menuDto, "Menu created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating menu with name {MenuName}", createMenuDto.MenuName);
            return ApiResponseDto<MenuDto>.ErrorResponse("An error occurred while creating the menu");
        }
    }

    public async Task<ApiResponseDto<MenuDto>> UpdateAsync(int id, UpdateMenuDto updateMenuDto)
    {
        try
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(updateMenuDto.MenuName))
            {
                return ApiResponseDto<MenuDto>.ErrorResponse("Menu name is required", 400);
            }

            var menu = await _unitOfWork.Repository<MstMenu>()
                .GetByConditionAsync(m => m.MenuId == id);

            if (menu == null)
            {
                return ApiResponseDto<MenuDto>.ErrorResponse("Menu not found", 404);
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

            _mapper.Map(updateMenuDto, menu);
            
            _unitOfWork.Repository<MstMenu>().Update(menu);
            await _unitOfWork.SaveChangesAsync();

            var menuDto = _mapper.Map<MenuDto>(menu);
            return ApiResponseDto<MenuDto>.SuccessResponse(menuDto, "Menu updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating menu with ID {MenuId}", id);
            return ApiResponseDto<MenuDto>.ErrorResponse("An error occurred while updating the menu");
        }
    }

    public async Task<ApiResponseDto<bool>> DeleteAsync(int id)
    {
        try
        {
            var menu = await _unitOfWork.Repository<MstMenu>()
                .GetByConditionAsync(m => m.MenuId == id);

            if (menu == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("Menu not found", 404);
            }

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

            _unitOfWork.Repository<MstMenu>().Delete(menu);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, "Menu deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting menu with ID {MenuId}", id);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while deleting the menu");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<MenuDto>>> GetActiveMenusAsync()
    {
        try
        {
            var menus = await _unitOfWork.Repository<MstMenu>()
                .GetAllByConditionAsync(m => m.IsActive == true);

            var menuDtos = _mapper.Map<IEnumerable<MenuDto>>(menus);
            return ApiResponseDto<IEnumerable<MenuDto>>.SuccessResponse(menuDtos, "Active menus retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving active menus");
            return ApiResponseDto<IEnumerable<MenuDto>>.ErrorResponse("An error occurred while retrieving active menus");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<MenuDto>>> GetMenusByParentAsync(int? parentId)
    {
        try
        {
            var menus = await _unitOfWork.Repository<MstMenu>()
                .GetAllByConditionAsync(m => m.ParentMenuId == parentId && m.IsActive == true);

            var menuDtos = _mapper.Map<IEnumerable<MenuDto>>(menus)
                .OrderBy(m => m.MenuOrder);

            return ApiResponseDto<IEnumerable<MenuDto>>.SuccessResponse(menuDtos, "Menus by parent retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving menus by parent {ParentId}", parentId);
            return ApiResponseDto<IEnumerable<MenuDto>>.ErrorResponse("An error occurred while retrieving menus by parent");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<MenuDto>>> GetMenuHierarchyAsync()
    {
        try
        {
            var allMenus = await _unitOfWork.Repository<MstMenu>()
                .GetAllByConditionAsync(m => m.IsActive == true);

            var menuDtos = _mapper.Map<IEnumerable<MenuDto>>(allMenus)
                .OrderBy(m => m.MenuOrder)
                .ToList();

            // Build hierarchy (you can enhance this to build a tree structure if needed)
            return ApiResponseDto<IEnumerable<MenuDto>>.SuccessResponse(menuDtos, "Menu hierarchy retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving menu hierarchy");
            return ApiResponseDto<IEnumerable<MenuDto>>.ErrorResponse("An error occurred while retrieving menu hierarchy");
        }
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
