using ChildApp_BRD.Controllers;
using ChildApp_BRD.DTOs;
using ChildApp_BRD.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChildApp_BRD.Controllers
{
    /// <summary>
    /// API Controller for Role and Permission Management
    /// </summary>
    [Authorize(Roles = "Administrator,Developer")]
    [ApiController]
    [Route("api/[controller]")]
    public class RoleApiController : BaseController
    {
    private new readonly IRoleService _roleService;
        private readonly ITblCommanService _userService; // Using TblCommanService instead of IUserService
        private new readonly ILogger<RoleApiController> _logger;

        public RoleApiController(
            IRoleService roleService,
            ITblCommanService userService,
            ILogger<RoleApiController> logger,
            IMenuService menuService) 
            : base(logger, menuService)
        {
            _roleService = roleService;
            _userService = userService;
            _logger = logger;
        }

        #region Role API Endpoints

        /// <summary>
        /// Get all roles
        /// </summary>
        [HttpGet("all")]
        public async Task<IActionResult> GetAllRoles()
        {
            try
            {
                LogInfo("API: Getting all roles");
                var roles = await _roleService.GetAllRolesAsync();
                return SuccessResponse(roles, "Roles retrieved successfully");
            }
            catch (Exception ex)
            {
                LogError(ex, "API: Error retrieving all roles");
                return ErrorResponse("Error loading roles");
            }
        }

        /// <summary>
        /// Bulk assign roles to users
        /// </summary>
        [HttpPost("users/bulk-assign-roles")]
        public async Task<IActionResult> BulkAssignRolesToUsers([FromBody] List<BulkRoleAssignmentDto> assignments)
        {
            try
            {
                LogInfo("API: Bulk assigning roles to users - Count: {Count}", assignments.Count);

                var successCount = 0;
                var errors = new List<string>();

                foreach (var assignment in assignments)
                {
                    try
                    {
                        // Get role IDs from role names
                        var allRoles = await _roleService.GetAllRolesAsync();
                        var roleIds = assignment.RoleNames.Select(roleName => 
                            allRoles.FirstOrDefault(r => r.RoleName == roleName)?.RoleId ?? 0)
                            .Where(id => id > 0)
                            .ToList();

                        if (roleIds.Any())
                        {
                            var result = await _roleService.UpdateUserRolesAsync(assignment.UserId, roleIds);
                            if (result)
                            {
                                successCount++;
                            }
                            else
                            {
                                errors.Add($"Failed to update roles for user {assignment.UserId}");
                            }
                        }
                        else if (assignment.RoleNames.Any())
                        {
                            errors.Add($"Invalid roles specified for user {assignment.UserId}");
                        }
                        else
                        {
                            // Clear all roles for this user
                            await _roleService.UpdateUserRolesAsync(assignment.UserId, new List<int>());
                            successCount++;
                        }
                    }
                    catch (Exception ex)
                    {
                        LogError(ex, "Error assigning roles to user {UserId}", assignment.UserId);
                        errors.Add($"Error assigning roles to user {assignment.UserId}: {ex.Message}");
                    }
                }

                if (errors.Any())
                {
                    return ErrorResponse($"Completed with {successCount} successes and {errors.Count} errors", errors);
                }

                return SuccessResponse(null, $"Successfully updated roles for {successCount} users");
            }
            catch (Exception ex)
            {
                LogError(ex, "API: Error bulk assigning roles to users");
                return ErrorResponse("Error assigning roles to users");
            }
        }

        /// <summary>
        /// Bulk assign menus to role
        /// </summary>
        [HttpPost("{roleId}/menus/bulk")]
        public async Task<IActionResult> BulkAssignMenusToRole(int roleId, [FromBody] List<CreateRoleMenuDto> roleMenus)
        {
            try
            {
                LogInfo("API: Bulk assigning menus to role - RoleId: {RoleId}, Count: {Count}", roleId, roleMenus.Count);

                var result = await _roleService.AssignMultipleMenusToRoleAsync(roleId, roleMenus);

                if (result)
                {
                    return SuccessResponse(null, $"Successfully assigned {roleMenus.Count} menus to role");
                }
                else
                {
                    return ErrorResponse("Failed to assign all menus to role");
                }
            }
            catch (Exception ex)
            {
                LogError(ex, "API: Error bulk assigning menus to role - RoleId: {RoleId}", roleId);
                return ErrorResponse("Error assigning menus to role");
            }
        }

        #endregion
    }
}

/// <summary>
/// DTO for bulk role assignment
/// </summary>
public class BulkRoleAssignmentDto
{
    public int UserId { get; set; }
    public List<string> RoleNames { get; set; } = new List<string>();
}