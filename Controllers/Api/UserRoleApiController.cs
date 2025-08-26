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
    public class UserRoleApiController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;
        private readonly ILogger<UserRoleApiController> _logger;

        public UserRoleApiController(IUserService userService, IRoleService roleService, ILogger<UserRoleApiController> logger)
        {
            _userService = userService;
            _roleService = roleService;
            _logger = logger;
        }

        [HttpPost("assign")]
        public async Task<IActionResult> AssignRole([FromBody] UserRoleAssignmentDto assignment)
        {
            try
            {
                var result = await _roleService.AssignRoleToUserAsync(assignment.UserId, assignment.RoleId);
                if (result)
                    return Ok(new { message = "Role assigned successfully" });
                else
                    return BadRequest(new { message = "Failed to assign role" });
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error assigning role {RoleId} to user {UserId}", assignment.RoleId, assignment.UserId);
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        [HttpDelete("remove")]
        public async Task<IActionResult> RemoveRole([FromBody] UserRoleAssignmentDto assignment)
        {
            try
            {
                var result = await _roleService.RemoveRoleFromUserAsync(assignment.UserId, assignment.RoleId);
                if (result)
                    return Ok(new { message = "Role removed successfully" });
                else
                    return BadRequest(new { message = "Failed to remove role" });
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error removing role {RoleId} from user {UserId}", assignment.RoleId, assignment.UserId);
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<UserRoleDto>>> GetUserRoles(int userId)
        {
            try
            {
                var userRoles = await _roleService.GetUserRolesAsync(userId);
                return Ok(userRoles);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error getting roles for user {UserId}", userId);
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        [HttpPut("user/{userId}/roles")]
        public async Task<IActionResult> UpdateUserRoles(int userId, [FromBody] List<int> roleIds)
        {
            try
            {
                var result = await _roleService.UpdateUserRolesAsync(userId, roleIds);
                if (result)
                    return Ok(new { message = "User roles updated successfully" });
                else
                    return BadRequest(new { message = "Failed to update user roles" });
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error updating roles for user {UserId}", userId);
                return StatusCode(500, new { message = "Internal server error" });
            }
        }
    }

    public class UserRoleAssignmentDto
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
    }
}
