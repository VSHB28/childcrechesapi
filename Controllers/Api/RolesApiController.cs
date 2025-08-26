using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System.Collections.Generic;
using ChildApp_BRD.DTOs;
using ChildApp_BRD.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace ChildApp_BRD.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = "Bearer")] // Explicitly use JWT Bearer authentication
    public class RolesApiController : ControllerBase
    {
        private readonly IRoleService _roleService;
        private readonly ILogger<RolesApiController> _logger;

        public RolesApiController(IRoleService roleService, ILogger<RolesApiController> logger)
        {
            _roleService = roleService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RoleDto>>> GetAll()
        {
            var roles = await _roleService.GetAllRolesAsync();
            return Ok(roles);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RoleDto>> Get(int id)
        {
            var role = await _roleService.GetRoleByIdAsync(id);
            if (role == null)
                return NotFound(new { message = "Role not found" });
            return Ok(role);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateRoleDto createDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var result = await _roleService.CreateRoleAsync(createDto);
            if (result)
                return Ok(new { message = "Role created successfully" });
            else
                return BadRequest(new { message = "Failed to create role" });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateRoleDto updateDto)
        {
            if (id != updateDto.RoleId)
                return BadRequest(new { message = "Invalid role ID" });
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var result = await _roleService.UpdateRoleAsync(updateDto);
            if (result)
                return Ok(new { message = "Role updated successfully" });
            else
                return BadRequest(new { message = "Failed to update role" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _roleService.DeleteRoleAsync(id);
            if (result)
                return Ok(new { message = "Role deleted successfully" });
            else
                return BadRequest(new { message = "Failed to delete role" });
        }
    }
}
