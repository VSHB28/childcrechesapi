using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChildCreches.Controllers.Api;

/// <summary>
/// API Controller for Master Role operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MstRoleController : ControllerBase
{
    private readonly IMstRoleservice _roleService;

    public MstRoleController(IMstRoleservice roleService)
    {
        _roleService = roleService;
    }

    /// <summary>
    /// Get all roles
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<MstRoleDto>>>> GetAllRoles()
    {
        var result = await _roleService.GetAllAsync();
        return Ok(result);
    }

    /// <summary>
    /// Get role by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponseDto<MstRoleDto>>> GetRoleById(int id)
    {
        var result = await _roleService.GetByIdAsync(id);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    /// <summary>
    /// Get active roles
    /// </summary>
    [HttpGet("active")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<MstRoleDto>>>> GetActiveRoles()
    {
        var result = await _roleService.GetActiveRolesAsync();
        return Ok(result);
    }

    /// <summary>
    /// Create new role
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ApiResponseDto<MstRoleDto>>> CreateRole([FromBody] CreateMstRoleDto createDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _roleService.CreateAsync(createDto);
        if (!result.Success)
            return BadRequest(result);
        
        return CreatedAtAction(nameof(GetRoleById), new { id = result.Data?.RoleId }, result);
    }

    /// <summary>
    /// Update role
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponseDto<MstRoleDto>>> UpdateRole(int id, [FromBody] UpdateMstRoleDto updateDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _roleService.UpdateAsync(id, updateDto);
        if (!result.Success)
            return BadRequest(result);
        
        return Ok(result);
    }

    /// <summary>
    /// Delete role
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponseDto<bool>>> DeleteRole(int id)
    {
        var result = await _roleService.DeleteAsync(id);
        if (!result.Success)
            return BadRequest(result);
        
        return Ok(result);
    }
}
