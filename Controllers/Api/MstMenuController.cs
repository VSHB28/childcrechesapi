using ChildApp_BRD.DTOs;
using ChildApp_BRD.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ChildApp_BRD.Controllers.Api;

/// <summary>
/// API Controller for Master Menu operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class MstMenuController : ControllerBase
{
    private readonly IMstMenuService _menuService;

    public MstMenuController(IMstMenuService menuService)
    {
        _menuService = menuService;
    }

    /// <summary>
    /// Assign menus to a role
    /// </summary>
    [HttpPost("assign-role-menus")]
    public async Task<ActionResult<ApiResponseDto<bool>>> AssignMenusToRole([FromBody] List<CreateRoleMenuDto> assignments, [FromQuery] int roleId, [FromQuery] decimal userId)
    {
        if (roleId <= 0 || userId <= 0)
        {
            return BadRequest(ApiResponseDto<bool>.ErrorResponse("Invalid roleId or userId", 400));
        }
        if (assignments == null || assignments.Count == 0)
        {
            return BadRequest(ApiResponseDto<bool>.ErrorResponse("No menu assignments provided", 400));
        }
        var result = await _menuService.AssignMenusToRoleAsync(assignments, roleId, userId);
        if (!result.Success)
            return BadRequest(result);
        return Ok(result);
    }

    /// <summary>
    /// Get all menus
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<MstMenuDto>>>> GetAllMenus()
    {
        var result = await _menuService.GetAllAsync();
        return Ok(result);
    }

    /// <summary>
    /// Get menu by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponseDto<MstMenuDto>>> GetMenuById(int id)
    {
        var result = await _menuService.GetByIdAsync(id);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    /// <summary>
    /// Get active menu hierarchy
    /// </summary>
    [HttpGet("active-hierarchy")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<MstMenuDto>>>> GetActiveMenuHierarchy()
    {
        var result = await _menuService.GetActiveMenuHierarchyAsync();
        return Ok(result);
    }

    /// <summary>
    /// Get menus by parent menu ID
    /// </summary>
    [HttpGet("by-parent/{parentMenuId?}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<MstMenuDto>>>> GetMenusByParentId(int? parentMenuId)
    {
        var result = await _menuService.GetMenusByParentIdAsync(parentMenuId);
        return Ok(result);
    }

    /// <summary>
    /// Get menus by role ID
    /// </summary>
    [HttpGet("by-role/{roleId}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<MstMenuDto>>>> GetMenusByRoleId(int roleId)
    {
        var result = await _menuService.GetMenusByRoleIdAsync(roleId);
        return Ok(result);
    }

    /// <summary>
    /// Get menus by user ID (based on user's assigned role)
    /// </summary>
    [HttpGet("by-user/{userId}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<MstMenuDto>>>> GetMenusByUserId(int userId)
    {
        var result = await _menuService.GetMenusByUserIdAsync(userId);
        return Ok(result);
    }

    /// <summary>
    /// Get menus for current logged-in user (pass userId in query parameter after login)
    /// </summary>
    [HttpGet("my-menus")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<MstMenuDto>>>> GetCurrentUserMenus([FromQuery] int userId)
    {
        if (userId <= 0)
        {
            return BadRequest(ApiResponseDto<IEnumerable<MstMenuDto>>.ErrorResponse("Invalid user ID", 400));
        }

        var result = await _menuService.GetMenusByUserIdAsync(userId);
        return Ok(result);
    }

    /// <summary>
    /// Create new menu
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ApiResponseDto<MstMenuDto>>> CreateMenu([FromBody] CreateMstMenuDto createDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _menuService.CreateAsync(createDto);
        if (!result.Success)
            return BadRequest(result);

        return CreatedAtAction(nameof(GetMenuById), new { id = result.Data?.MenuId }, result);
    }

    /// <summary>
    /// Update menu
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponseDto<MstMenuDto>>> UpdateMenu(int id, [FromBody] UpdateMstMenuDto updateDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _menuService.UpdateAsync(id, updateDto);
        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }

    /// <summary>
    /// Delete menu
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponseDto<bool>>> DeleteMenu(int id)
    {
        var result = await _menuService.DeleteAsync(id);
        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }

    // TODO: These methods should be removed and use the RolesController endpoints instead
    /*
    // Interface methods
    [HttpGet("role-menu-assignments")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<RoleMenuDto>>>> GetRoleMenuAssignments([FromQuery] int roleId)
    {
        var result = await _menuService.GetRoleMenuAssignmentsAsync(roleId);
        return Ok(result);
    }

    [HttpGet("role-menu-assignments-paginated")]
    public async Task<ActionResult<ApiResponseDto<PaginatedResponseDto<RoleMenuDto>>>> GetRoleMenuAssignmentsPaginated([FromQuery] int roleId, [FromQuery] PaginationDto pagination)
    {
        var result = await _menuService.GetRoleMenuAssignmentsPaginatedAsync(roleId, pagination);
        return Ok(result);
    }

    [HttpGet("all-role-menu-assignments")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<RoleMenuDto>>>> GetAllRoleMenuAssignments()
    {
        var result = await _menuService.GetAllRoleMenuAssignmentsAsync();
        return Ok(result);
    }

    [HttpGet("all-role-menu-assignments-paginated")]
    public async Task<ActionResult<ApiResponseDto<PaginatedResponseDto<RoleMenuDto>>>> GetAllRoleMenuAssignmentsPaginated([FromQuery] PaginationDto pagination)
    {
        var result = await _menuService.GetAllRoleMenuAssignmentsPaginatedAsync(pagination);
        return Ok(result);
    }
    */
}
