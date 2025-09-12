using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ChildApp_BRD.DTOs;
using ChildApp_BRD.Interfaces;

namespace ChildApp_BRD.Controllers.Api;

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

    /// <summary>
    /// Get all roles
    /// </summary>
    /// <returns>List of roles</returns>
    [HttpGet]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<RoleDto>>>> GetRoles()
    {
        var result = await _roleService.GetAllAsync();
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Get role by ID
    /// </summary>
    /// <param name="id">Role ID</param>
    /// <returns>Role details</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponseDto<RoleDto>>> GetRole(int id)
    {
        var result = await _roleService.GetByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Create a new role
    /// </summary>
    /// <param name="createRoleDto">Role creation data</param>
    /// <returns>Created role</returns>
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

    /// <summary>
    /// Update an existing role
    /// </summary>
    /// <param name="id">Role ID</param>
    /// <param name="updateRoleDto">Role update data</param>
    /// <returns>Updated role</returns>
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

    /// <summary>
    /// Delete a role
    /// </summary>
    /// <param name="id">Role ID</param>
    /// <returns>Success status</returns>
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponseDto<bool>>> DeleteRole(int id)
    {
        var result = await _roleService.DeleteAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Get active roles only
    /// </summary>
    /// <returns>List of active roles</returns>
    [HttpGet("active")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<RoleDto>>>> GetActiveRoles()
    {
        var result = await _roleService.GetActiveRolesAsync();
        return StatusCode(result.StatusCode, result);
    }
}
