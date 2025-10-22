using AutoMapper;
using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using ChildCreches.Data;
using ChildCreches.Models;
using Microsoft.Extensions.Logging;

namespace ChildCreches.Services;

/// <summary>
/// Service for Master Menu operations
/// </summary>
public class MstMenuservice : BaseService<MstMenu, MstMenuDto, CreateMstMenuDto, UpdateMstMenuDto>, IMstMenuservice
{
    private readonly IUnitOfWork _unitOfWork;

    public MstMenuservice(IUnitOfWork unitOfWork, IMapper mapper, ILogger<MstMenuservice> logger)
        : base(unitOfWork.Repository<MstMenu>(), mapper, logger)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponseDto<IEnumerable<MstMenuDto>>> GetAllAsync()
    {
        return await base.GetAllAsync();
    }

    public async Task<ApiResponseDto<MstMenuDto>> GetByIdAsync(int id)
    {
        return await base.GetByIdAsync(id);
    }

    public override async Task<ApiResponseDto<MstMenuDto>> CreateAsync(CreateMstMenuDto createDto)
    {
        try
        {
            _logger.LogInformation("Starting menu creation with data: {@CreateDto}", createDto);
            
            // Get the next MenuId (max + 1)
            var menus = await _unitOfWork.Repository<MstMenu>().GetAllAsync();
            var maxMenuId = menus.Any() ? menus.Max(m => m.MenuId) : 0;
            var nextMenuId = maxMenuId + 1;
            _logger.LogInformation("Next MenuId will be: {NextMenuId}", nextMenuId);
            
            // Map the DTO to entity
            var menu = _mapper.Map<MstMenu>(createDto);
            menu.MenuId = nextMenuId;
            menu.CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow);
            menu.Createdby = null; // Set to null to avoid constraint issues
            
            _logger.LogInformation("Adding menu to repository");
            await _unitOfWork.Repository<MstMenu>().AddAsync(menu);
            
            _logger.LogInformation("Saving changes to database...");
            await _unitOfWork.SaveChangesAsync();
            _logger.LogInformation("Changes saved successfully");
            
            var menuDto = _mapper.Map<MstMenuDto>(menu);
            return ApiResponseDto<MstMenuDto>.SuccessResponse(menuDto, "MstMenu created successfully", 201);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating menu: {Message}", ex.Message);
            _logger.LogError("Stack trace: {StackTrace}", ex.StackTrace);
            
            var innerEx = ex.InnerException;
            if (innerEx != null)
            {
                _logger.LogError("Inner exception: {InnerMessage}", innerEx.Message);
                _logger.LogError("Inner stack trace: {InnerStackTrace}", innerEx.StackTrace);
            }
            
            var detailedMessage = ex.InnerException?.Message ?? ex.Message;
            return ApiResponseDto<MstMenuDto>.ErrorResponse($"An error occurred while creating the menu: {detailedMessage}");
        }
    }

    public override async Task<ApiResponseDto<MstMenuDto>> UpdateAsync(int id, UpdateMstMenuDto updateDto)
    {
        try
        {
            var result = await base.UpdateAsync(id, updateDto);
            if (result.Success)
            {
                await _unitOfWork.SaveChangesAsync();
            }
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating menu {MenuId}", id);
            return ApiResponseDto<MstMenuDto>.ErrorResponse("An error occurred while updating the menu");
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
            _logger.LogError(ex, "Error deleting menu {MenuId}", id);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while deleting the menu");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<MstMenuDto>>> GetActiveMenuHierarchyAsync()
    {
        return await base.FindAsync(m => m.IsActive == true);
    }

    public async Task<ApiResponseDto<IEnumerable<MstMenuDto>>> GetMenusByParentIdAsync(int? ParentMenuId)
    {
        return await base.FindAsync(m => m.ParentMenuId == ParentMenuId && m.IsActive == true);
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

    /// <summary>
    /// Get role menu assignments for a specific role
    /// </summary>
    public async Task<ApiResponseDto<IEnumerable<RoleMenuDto>>> GetRoleMenuAssignmentsAsync(int RoleId)
    {
        try
        {
            var roleMenus = await _unitOfWork.Repository<TblRoleMenu>()
                .GetAllByConditionAsync(rm => rm.RoleId == RoleId);

            if (!roleMenus.Any())
            {
                return ApiResponseDto<IEnumerable<RoleMenuDto>>.SuccessResponse(
                    new List<RoleMenuDto>(), "No menu assignments found for this role");
            }

            // Get menu details for each role-menu assignment
            var menuIds = roleMenus.Select(rm => rm.MenuId).ToList();
            var menus = await _unitOfWork.Repository<MstMenu>()
                .GetAllByConditionAsync(m => menuIds.Contains(m.MenuId));

            var roleMenuDtos = new List<RoleMenuDto>();
            foreach (var roleMenu in roleMenus)
            {
                var menu = menus.FirstOrDefault(m => m.MenuId == roleMenu.MenuId);
                if (menu != null)
                {
                    roleMenuDtos.Add(new RoleMenuDto
                    {
                        RoleMenuId = roleMenu.RoleMenuId,
                        RoleId = roleMenu.RoleId,
                        MenuId = roleMenu.MenuId,
                        MenuName = menu.MenuName,
                        MenuUrl = menu.MenuUrl,
                        MenuIcon = menu.MenuIcon,
                        DisplayOrder = menu.DisplayOrder,
                        ParentMenuId = menu.ParentMenuId,
                        CanView = roleMenu.CanView,
                        CanCreate = roleMenu.CanCreate,
                        CanEdit = roleMenu.CanEdit,
                        CanDelete = roleMenu.CanDelete,
                        IsActive = menu.IsActive
                    });
                }
            }

            return ApiResponseDto<IEnumerable<RoleMenuDto>>.SuccessResponse(roleMenuDtos, "Role menu assignments retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving role menu assignments for role ID {RoleId}", RoleId);
            return ApiResponseDto<IEnumerable<RoleMenuDto>>.ErrorResponse("An error occurred while retrieving role menu assignments");
        }
    }

    /// <summary>
    /// Get role menu assignments for a specific role with pagination
    /// </summary>
    public async Task<ApiResponseDto<PaginatedResponseDto<RoleMenuDto>>> GetRoleMenuAssignmentsPaginatedAsync(int RoleId, PaginationDto pagination)
    {
        try
        {
            var roleMenus = await _unitOfWork.Repository<TblRoleMenu>()
                .GetAllByConditionAsync(rm => rm.RoleId == RoleId);

            var totalRecords = roleMenus.Count();
            var totalPages = (int)Math.Ceiling((double)totalRecords / pagination.PageSize);
            var skip = (pagination.PageNumber - 1) * pagination.PageSize;

            var pagedRoleMenus = roleMenus.Skip(skip).Take(pagination.PageSize).ToList();

            if (!pagedRoleMenus.Any())
            {
                var emptyResponse = new PaginatedResponseDto<RoleMenuDto>
                {
                    Data = new List<RoleMenuDto>(),
                    TotalRecords = 0,
                    TotalPages = 0,
                    CurrentPage = pagination.PageNumber,
                    PageSize = pagination.PageSize,
                    HasNextPage = false,
                    HasPreviousPage = false
                };
                return ApiResponseDto<PaginatedResponseDto<RoleMenuDto>>.SuccessResponse(emptyResponse, "No menu assignments found for this role");
            }

            // Get menu details for each role-menu assignment
            var menuIds = pagedRoleMenus.Select(rm => rm.MenuId).ToList();
            var menus = await _unitOfWork.Repository<MstMenu>()
                .GetAllByConditionAsync(m => menuIds.Contains(m.MenuId));

            var roleMenuDtos = new List<RoleMenuDto>();
            foreach (var roleMenu in pagedRoleMenus)
            {
                var menu = menus.FirstOrDefault(m => m.MenuId == roleMenu.MenuId);
                if (menu != null)
                {
                    roleMenuDtos.Add(new RoleMenuDto
                    {
                        RoleMenuId = roleMenu.RoleMenuId,
                        RoleId = roleMenu.RoleId,
                        MenuId = roleMenu.MenuId,
                        MenuName = menu.MenuName,
                        MenuUrl = menu.MenuUrl,
                        MenuIcon = menu.MenuIcon,
                        DisplayOrder = menu.DisplayOrder,
                        ParentMenuId = menu.ParentMenuId,
                        CanView = roleMenu.CanView,
                        CanCreate = roleMenu.CanCreate,
                        CanEdit = roleMenu.CanEdit,
                        CanDelete = roleMenu.CanDelete,
                        IsActive = menu.IsActive
                    });
                }
            }

            var paginatedResponse = new PaginatedResponseDto<RoleMenuDto>
            {
                Data = roleMenuDtos,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                CurrentPage = pagination.PageNumber,
                PageSize = pagination.PageSize,
                HasNextPage = pagination.PageNumber < totalPages,
                HasPreviousPage = pagination.PageNumber > 1
            };

            return ApiResponseDto<PaginatedResponseDto<RoleMenuDto>>.SuccessResponse(paginatedResponse, "Role menu assignments retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving paginated role menu assignments for role ID {RoleId}", RoleId);
            return ApiResponseDto<PaginatedResponseDto<RoleMenuDto>>.ErrorResponse("An error occurred while retrieving role menu assignments");
        }
    }

    /// <summary>
    /// Get all role menu assignments across all roles
    /// </summary>
    public async Task<ApiResponseDto<IEnumerable<RoleMenuDto>>> GetAllRoleMenuAssignmentsAsync()
    {
        try
        {
            var roleMenus = await _unitOfWork.Repository<TblRoleMenu>().GetAllAsync();

            if (!roleMenus.Any())
            {
                return ApiResponseDto<IEnumerable<RoleMenuDto>>.SuccessResponse(
                    new List<RoleMenuDto>(), "No menu assignments found");
            }

            // Get menu details for each role-menu assignment
            var menuIds = roleMenus.Select(rm => rm.MenuId).ToList();
            var menus = await _unitOfWork.Repository<MstMenu>()
                .GetAllByConditionAsync(m => menuIds.Contains(m.MenuId));

            var roleMenuDtos = new List<RoleMenuDto>();
            foreach (var roleMenu in roleMenus)
            {
                var menu = menus.FirstOrDefault(m => m.MenuId == roleMenu.MenuId);
                if (menu != null)
                {
                    roleMenuDtos.Add(new RoleMenuDto
                    {
                        RoleMenuId = roleMenu.RoleMenuId,
                        RoleId = roleMenu.RoleId,
                        MenuId = roleMenu.MenuId,
                        MenuName = menu.MenuName,
                        MenuUrl = menu.MenuUrl,
                        MenuIcon = menu.MenuIcon,
                        DisplayOrder = menu.DisplayOrder,
                        ParentMenuId = menu.ParentMenuId,
                        CanView = roleMenu.CanView,
                        CanCreate = roleMenu.CanCreate,
                        CanEdit = roleMenu.CanEdit,
                        CanDelete = roleMenu.CanDelete,
                        IsActive = menu.IsActive
                    });
                }
            }

            return ApiResponseDto<IEnumerable<RoleMenuDto>>.SuccessResponse(roleMenuDtos, "All role menu assignments retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all role menu assignments");
            return ApiResponseDto<IEnumerable<RoleMenuDto>>.ErrorResponse("An error occurred while retrieving all role menu assignments");
        }
    }

    /// <summary>
    /// Get all role menu assignments across all roles with pagination
    /// </summary>
    public async Task<ApiResponseDto<PaginatedResponseDto<RoleMenuDto>>> GetAllRoleMenuAssignmentsPaginatedAsync(PaginationDto pagination)
    {
        try
        {
            var roleMenus = await _unitOfWork.Repository<TblRoleMenu>().GetAllAsync();

            var totalRecords = roleMenus.Count();
            var totalPages = (int)Math.Ceiling((double)totalRecords / pagination.PageSize);
            var skip = (pagination.PageNumber - 1) * pagination.PageSize;

            var pagedRoleMenus = roleMenus.Skip(skip).Take(pagination.PageSize).ToList();

            if (!pagedRoleMenus.Any())
            {
                var emptyResponse = new PaginatedResponseDto<RoleMenuDto>
                {
                    Data = new List<RoleMenuDto>(),
                    TotalRecords = 0,
                    TotalPages = 0,
                    CurrentPage = pagination.PageNumber,
                    PageSize = pagination.PageSize,
                    HasNextPage = false,
                    HasPreviousPage = false
                };
                return ApiResponseDto<PaginatedResponseDto<RoleMenuDto>>.SuccessResponse(emptyResponse, "No menu assignments found");
            }

            // Get menu details for each role-menu assignment
            var menuIds = pagedRoleMenus.Select(rm => rm.MenuId).ToList();
            var menus = await _unitOfWork.Repository<MstMenu>()
                .GetAllByConditionAsync(m => menuIds.Contains(m.MenuId));

            var roleMenuDtos = new List<RoleMenuDto>();
            foreach (var roleMenu in pagedRoleMenus)
            {
                var menu = menus.FirstOrDefault(m => m.MenuId == roleMenu.MenuId);
                if (menu != null)
                {
                    roleMenuDtos.Add(new RoleMenuDto
                    {
                        RoleMenuId = roleMenu.RoleMenuId,
                        RoleId = roleMenu.RoleId,
                        MenuId = roleMenu.MenuId,
                        MenuName = menu.MenuName,
                        MenuUrl = menu.MenuUrl,
                        MenuIcon = menu.MenuIcon,
                        DisplayOrder = menu.DisplayOrder,
                        ParentMenuId = menu.ParentMenuId,
                        CanView = roleMenu.CanView,
                        CanCreate = roleMenu.CanCreate,
                        CanEdit = roleMenu.CanEdit,
                        CanDelete = roleMenu.CanDelete,
                        IsActive = menu.IsActive
                    });
                }
            }

            var paginatedResponse = new PaginatedResponseDto<RoleMenuDto>
            {
                Data = roleMenuDtos,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                CurrentPage = pagination.PageNumber,
                PageSize = pagination.PageSize,
                HasNextPage = pagination.PageNumber < totalPages,
                HasPreviousPage = pagination.PageNumber > 1
            };

            return ApiResponseDto<PaginatedResponseDto<RoleMenuDto>>.SuccessResponse(paginatedResponse, "All role menu assignments retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving paginated all role menu assignments");
            return ApiResponseDto<PaginatedResponseDto<RoleMenuDto>>.ErrorResponse("An error occurred while retrieving all role menu assignments");
        }
    }
}
