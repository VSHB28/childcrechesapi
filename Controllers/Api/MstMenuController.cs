using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ChildCreches.Controllers.Api;


[ApiController]
[Route("api/[controller]")]
public class MstMenuController : ControllerBase
{
    private readonly IMstMenuservice _menuService;

    public MstMenuController(IMstMenuservice menuService)
    {
        _menuService = menuService;
    }

    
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

   
    [HttpGet]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<MstMenuDto>>>> GetAllMenus()
    {
        var result = await _menuService.GetAllAsync();
        return Ok(result);
    }

    
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponseDto<MstMenuDto>>> GetMenuById(int id)
    {
        var result = await _menuService.GetByIdAsync(id);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    
    [HttpGet("active-hierarchy")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<MstMenuDto>>>> GetActiveMenuHierarchy()
    {
        var result = await _menuService.GetActiveMenuHierarchyAsync();
        return Ok(result);
    }

    [HttpGet("by-parent/{ParentMenuId?}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<MstMenuDto>>>> GetMenusByParentId(int? ParentMenuId)
    {
        var result = await _menuService.GetMenusByParentIdAsync(ParentMenuId);
        return Ok(result);
    }

   
    [HttpGet("by-role/{RoleId}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<MstMenuDto>>>> GetMenusByRoleId(int RoleId)
    {
        var result = await _menuService.GetMenusByRoleIdAsync(RoleId);
        return Ok(result);
    }

   
    [HttpGet("by-user/{UserId}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<MstMenuDto>>>> GetMenusByUserId(int UserId)
    {
        var result = await _menuService.GetMenusByUserIdAsync(UserId);
        return Ok(result);
    }

    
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
