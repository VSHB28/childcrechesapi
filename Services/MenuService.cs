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
            var menu = await _unitOfWork.Repository<Mstmenu>()
                .GetByConditionAsync(m => m.Menuid == id);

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
            var menus = await _unitOfWork.Repository<Mstmenu>()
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
            var existingMenu = await _unitOfWork.Repository<Mstmenu>()
                .GetByConditionAsync(m => !string.IsNullOrEmpty(m.Menuname) && 
                                         m.Menuname.ToLower() == createMenuDto.MenuName.ToLower());

            if (existingMenu != null)
            {
                return ApiResponseDto<MenuDto>.ErrorResponse("Menu name already exists", 400);
            }

            // Validate parent menu if specified
            if (createMenuDto.ParentMenuId.HasValue)
            {
                var parentMenu = await _unitOfWork.Repository<Mstmenu>()
                    .GetByConditionAsync(m => m.Menuid == createMenuDto.ParentMenuId.Value);

                if (parentMenu == null)
                {
                    return ApiResponseDto<MenuDto>.ErrorResponse("Parent menu not found", 400);
                }
            }

            var menu = _mapper.Map<Mstmenu>(createMenuDto);
            
            await _unitOfWork.Repository<Mstmenu>().AddAsync(menu);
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

            var menu = await _unitOfWork.Repository<Mstmenu>()
                .GetByConditionAsync(m => m.Menuid == id);

            if (menu == null)
            {
                return ApiResponseDto<MenuDto>.ErrorResponse("Menu not found", 404);
            }

            // Check if menu name already exists (excluding current menu)
            var existingMenu = await _unitOfWork.Repository<Mstmenu>()
                .GetByConditionAsync(m => !string.IsNullOrEmpty(m.Menuname) && 
                                         m.Menuname.ToLower() == updateMenuDto.MenuName.ToLower() && 
                                         m.Menuid != id);

            if (existingMenu != null)
            {
                return ApiResponseDto<MenuDto>.ErrorResponse("Menu name already exists", 400);
            }

            // Validate parent menu if specified
            if (updateMenuDto.ParentMenuId.HasValue)
            {
                var parentMenu = await _unitOfWork.Repository<Mstmenu>()
                    .GetByConditionAsync(m => m.Menuid == updateMenuDto.ParentMenuId.Value);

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
            
            _unitOfWork.Repository<Mstmenu>().Update(menu);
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
            var menu = await _unitOfWork.Repository<Mstmenu>()
                .GetByConditionAsync(m => m.Menuid == id);

            if (menu == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("Menu not found", 404);
            }

            // Check if menu has child menus
            var childMenus = await _unitOfWork.Repository<Mstmenu>()
                .GetByConditionAsync(m => m.Parentmenuid == id);

            if (childMenus != null)
            {
                return ApiResponseDto<bool>.ErrorResponse("Cannot delete menu as it has child menus", 400);
            }

            // Check if menu is being used in role permissions
            var roleMenus = await _unitOfWork.Repository<Tblrolemenu>()
                .GetByConditionAsync(rm => rm.Menuid == id);

            if (roleMenus != null)
            {
                return ApiResponseDto<bool>.ErrorResponse("Cannot delete menu as it is assigned to roles", 400);
            }

            _unitOfWork.Repository<Mstmenu>().Delete(menu);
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
            var menus = await _unitOfWork.Repository<Mstmenu>()
                .GetAllByConditionAsync(m => m.Isactive == true);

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
            var menus = await _unitOfWork.Repository<Mstmenu>()
                .GetAllByConditionAsync(m => m.Parentmenuid == parentId && m.Isactive == true);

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
            var allMenus = await _unitOfWork.Repository<Mstmenu>()
                .GetAllByConditionAsync(m => m.Isactive == true);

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

    public async Task<ApiResponseDto<IEnumerable<RoleMenuDto>>> GetMenusByRoleIdAsync(int roleId)
    {
        try
        {
            var roleMenus = await _unitOfWork.Repository<Tblrolemenu>()
                .GetAllByConditionAsync(rm => rm.Roleid == roleId);

            if (!roleMenus.Any())
            {
                return ApiResponseDto<IEnumerable<RoleMenuDto>>.SuccessResponse(
                    new List<RoleMenuDto>(), 
                    "No menus found for this role");
            }

            var menuIds = roleMenus.Select(rm => rm.Menuid).ToList();
            var menus = await _unitOfWork.Repository<Mstmenu>()
                .GetAllByConditionAsync(m => menuIds.Contains(m.Menuid) && m.Isactive == true);

            var roleMenuDtos = (from rm in roleMenus
                               join m in menus on rm.Menuid equals m.Menuid
                               select new RoleMenuDto
                               {
                                   MenuId = m.Menuid,
                                   MenuName = m.Menuname,
                                   MenuUrl = m.Menuurl,
                                   MenuIcon = m.Menuicon,
                                   DisplayOrder = m.Displayorder,
                                   ParentMenuId = m.Parentmenuid,
                                   IsActive = m.Isactive,
                                   CanView = rm.Canview ?? false,
                                   CanCreate = rm.Cancreate ?? false,
                                   CanEdit = rm.Canedit ?? false,
                                   CanDelete = rm.Candelete ?? false
                               })
                               .OrderBy(rm => rm.DisplayOrder)
                               .ToList();

            return ApiResponseDto<IEnumerable<RoleMenuDto>>.SuccessResponse(
                roleMenuDtos, 
                "Role-based menus retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving menus for role ID {RoleId}", roleId);
            return ApiResponseDto<IEnumerable<RoleMenuDto>>.ErrorResponse("An error occurred while retrieving role-based menus");
        }
    }
}
