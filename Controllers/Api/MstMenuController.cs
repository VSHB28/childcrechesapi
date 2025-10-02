using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ChildCreches.Controllers.Api;

/// <summary>
/// API Controller for Master Menu operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class MstMenuController : ControllerBase
{
    private readonly IMstMenuservice _menuService;

    public MstMenuController(IMstMenuservice menuService)
    {
        _menuService = menuService;
    }

    /// <summary>
    /// Assign menus to a role
    /// </summary>
    [HttpPost("assign-role-menus")]
    public async Task<ActionResult<ApiResponseDto<bool>>> AssignMenusToRole([FromBody] List<CreateRoleMenuDto> assignments, [FromQuery] int RoleId, [FromQuery] decimal UserId)
    {
        if (RoleId <= 0 || UserId <= 0)
        {
            return BadRequest(ApiResponseDto<bool>.ErrorResponse("Invalid RoleId or UserId", 400));
        }
        if (assignments == null || assignments.Count == 0)
        {
            return BadRequest(ApiResponseDto<bool>.ErrorResponse("No menu assignments provided", 400));
        }
        var result = await _menuService.AssignMenusToRoleAsync(assignments, RoleId, UserId);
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
    [HttpGet("by-parent/{ParentMenuId?}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<MstMenuDto>>>> GetMenusByParentId(int? ParentMenuId)
    {
        var result = await _menuService.GetMenusByParentIdAsync(ParentMenuId);
        return Ok(result);
    }

    /// <summary>
    /// Get menus by role ID
    /// </summary>
    [HttpGet("by-role/{RoleId}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<MstMenuDto>>>> GetMenusByRoleId(int RoleId)
    {
        var result = await _menuService.GetMenusByRoleIdAsync(RoleId);
        return Ok(result);
    }

    /// <summary>
    /// Get menus by user ID (based on user's assigned role)
    /// </summary>
    [HttpGet("by-user/{UserId}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<MstMenuDto>>>> GetMenusByUserId(int UserId)
    {
        var result = await _menuService.GetMenusByUserIdAsync(UserId);
        return Ok(result);
    }

    /// <summary>
    /// Get menus for current logged-in user (pass UserId in query parameter after login)
    /// </summary>
    [HttpGet("my-menus")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<MstMenuDto>>>> GetCurrentUserMenus([FromQuery] int UserId)
    {
        if (UserId <= 0)
        {
            return BadRequest(ApiResponseDto<IEnumerable<MstMenuDto>>.ErrorResponse("Invalid user ID", 400));
        }

        var result = await _menuService.GetMenusByUserIdAsync(UserId);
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
    public async Task<ActionResult<ApiResponseDto<IEnumerable<RoleMenuDto>>>> GetRoleMenuAssignments([FromQuery] int RoleId)
    {
        var result = await _menuService.GetRoleMenuAssignmentsAsync(RoleId);
        return Ok(result);
    }

    [HttpGet("role-menu-assignments-paginated")]
    public async Task<ActionResult<ApiResponseDto<PaginatedResponseDto<RoleMenuDto>>>> GetRoleMenuAssignmentsPaginated([FromQuery] int RoleId, [FromQuery] PaginationDto pagination)
    {
        var result = await _menuService.GetRoleMenuAssignmentsPaginatedAsync(RoleId, pagination);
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
