using AutoMapper;
using ChildApp_BRD.DTOs;
using ChildApp_BRD.Interfaces;
using ChildApp_BRD.Models;
using Microsoft.Extensions.Logging;

namespace ChildApp_BRD.Services;

/// <summary>
/// Service for Master Menu operations
/// </summary>
public class MstMenuService : IMstMenuService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<MstMenuService> _logger;

    public MstMenuService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<MstMenuService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ApiResponseDto<IEnumerable<MstMenuDto>>> GetAllAsync()
    {
        try
        {
            var menus = await _unitOfWork.Repository<Mstmenu>().GetAllAsync();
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
            var menu = await _unitOfWork.Repository<Mstmenu>().GetByIdAsync(id);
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
            var menu = _mapper.Map<Mstmenu>(createDto);
            await _unitOfWork.Repository<Mstmenu>().AddAsync(menu);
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
            var menu = await _unitOfWork.Repository<Mstmenu>().GetByIdAsync(id);
            if (menu == null)
                return ApiResponseDto<MstMenuDto>.ErrorResponse("Menu not found", 404);

            _mapper.Map(updateDto, menu);
            _unitOfWork.Repository<Mstmenu>().Update(menu);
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
            var menu = await _unitOfWork.Repository<Mstmenu>().GetByIdAsync(id);
            if (menu == null)
                return ApiResponseDto<bool>.ErrorResponse("Menu not found", 404);

            _unitOfWork.Repository<Mstmenu>().Delete(menu);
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
            var menus = await _unitOfWork.Repository<Mstmenu>()
                .GetAllByConditionAsync(m => m.Isactive == true);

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

    public async Task<ApiResponseDto<IEnumerable<MstMenuDto>>> GetMenusByParentIdAsync(int? parentMenuId)
    {
        try
        {
            var menus = await _unitOfWork.Repository<Mstmenu>()
                .GetAllByConditionAsync(m => m.Parentmenuid == parentMenuId && m.Isactive == true);

            var menuDtos = _mapper.Map<IEnumerable<MstMenuDto>>(menus)
                .OrderBy(m => m.DisplayOrder)
                .ThenBy(m => m.MenuName);

            return ApiResponseDto<IEnumerable<MstMenuDto>>.SuccessResponse(menuDtos, $"Menus for parent {parentMenuId} retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving menus by parent ID {ParentMenuId}", parentMenuId);
            return ApiResponseDto<IEnumerable<MstMenuDto>>.ErrorResponse("An error occurred while retrieving menus");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<MstMenuDto>>> GetMenusByRoleIdAsync(int roleId)
    {
        try
        {
            // This would require joining with role-menu mapping table
            // For now, return all active menus (implement role-based filtering later)
            return await GetActiveMenuHierarchyAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving menus by role ID {RoleId}", roleId);
            return ApiResponseDto<IEnumerable<MstMenuDto>>.ErrorResponse("An error occurred while retrieving menus for role");
        }
    }
}
