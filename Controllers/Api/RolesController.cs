using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ChildCreches.DTOs;
using ChildCreches.Interfaces;

namespace ChildCreches.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RolesController : ControllerBase
{
    private readonly IRoleService _roleService;
    private readonly ILogger<RolesController> _logger;

    public RolesController(IRoleService roleService, ILogger<RolesController> logger)
    {
        _roleService = roleService;
        _logger = logger;
    }

   
    [HttpGet]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<RoleDto>>>> GetRoles()
    {
        var result = await _roleService.GetAllAsync();
        return StatusCode(result.StatusCode, result);
    }

   
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponseDto<RoleDto>>> GetRole(int id)
    {
        var result = await _roleService.GetByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    
    [HttpPost]
    public async Task<ActionResult<ApiResponseDto<RoleDto>>> CreateRole(CreateRoleDto createRoleDto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            var errorResponse = ApiResponseDto<RoleDto>.ErrorResponse(errors);
            return BadRequest(errorResponse);
        }

        var result = await _roleService.CreateAsync(createRoleDto);
        return StatusCode(result.StatusCode, result);
    }

   
    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponseDto<RoleDto>>> UpdateRole(int id, UpdateRoleDto updateRoleDto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            var errorResponse = ApiResponseDto<RoleDto>.ErrorResponse(errors);
            return BadRequest(errorResponse);
        }

        var result = await _roleService.UpdateAsync(id, updateRoleDto);
        return StatusCode(result.StatusCode, result);
    }

    
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponseDto<bool>>> DeleteRole(int id)
    {
        var result = await _roleService.DeleteAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    
    [HttpGet("active")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<RoleDto>>>> GetActiveRoles()
    {
        var result = await _roleService.GetActiveRolesAsync();
        return StatusCode(result.StatusCode, result);
    }

   
    [HttpGet("{RoleId}/menus")]
    public async Task<ActionResult<ApiResponseDto<RoleMenuAssignmentDto>>> GetRoleMenuAssignments(int RoleId)
    {
        var result = await _roleService.GetRoleMenuAssignmentsAsync(RoleId);
        return StatusCode(result.StatusCode, result);
    }

   
    [HttpPost("assign-menus")]
    public async Task<ActionResult<ApiResponseDto<bool>>> AssignMenusToRole([FromBody] AssignMenusToRoleDto assignmentDto)
    {
        var result = await _roleService.AssignMenusToRoleAsync(assignmentDto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPut("{RoleId}/menus")]
    public async Task<ActionResult<ApiResponseDto<bool>>> UpdateRoleMenuPermissions(int RoleId, [FromBody] List<MenuAssignmentDto> menuAssignments)
    {
        var result = await _roleService.UpdateRoleMenuPermissionsAsync(RoleId, menuAssignments);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("{RoleId}/menus/{MenuId}")]
    public async Task<ActionResult<ApiResponseDto<bool>>> RemoveMenuFromRole(int RoleId, int MenuId)
    {
        var result = await _roleService.RemoveMenuFromRoleAsync(RoleId, MenuId);
        return StatusCode(result.StatusCode, result);
    }
}
