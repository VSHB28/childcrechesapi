using ChildApp_BRD.DTOs;
using ChildApp_BRD.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChildApp_BRD.Controllers.Mvc
{
    /// <summary>
    /// Controller for User Role Assignment functionality
    /// </summary>
    [Authorize(Roles = "Administrator,Developer")]
    public class UserRoleController : BaseController
    {
    private new readonly IRoleService _roleService;
        private readonly ITblCommanService _userService;
        private new readonly ILogger<UserRoleController> _logger;

        public UserRoleController(
            IRoleService roleService,
            ITblCommanService userService,
            ILogger<UserRoleController> logger,
            IMenuService menuService) 
            : base(logger, menuService)
        {
            _roleService = roleService;
            _userService = userService;
            _logger = logger;
        }

        /// <summary>
        /// Display User Role Assignment interface
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Assignment()
        {
            try
            {
                LogInfo("Loading User Role Assignment view");

                var users = await _userService.GetAllAsync();
                var activeUsers = users.Where(u => u.IsActive == true).ToList();

                ViewData["Title"] = "User Role Assignment";
                ViewData["PageDescription"] = "Assign roles to users for access control";

                return View(activeUsers);
            }
            catch (Exception ex)
            {
                LogError(ex, "Error loading User Role Assignment view");
                SetErrorMessage("Error loading user data. Please try again.");
                return RedirectToAction("Index", "RoleMvc");
            }
        }

        /// <summary>
        /// Display role assignment matrix
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Matrix()
        {
            try
            {
                LogInfo("Loading role assignment matrix");

                var users = await _userService.GetAllAsync();
                var roles = await _roleService.GetAllRolesAsync();
                
                var activeUsers = users.Where(u => u.IsActive == true).ToList();
                var activeRoles = roles.Where(r => r.IsActive == true).ToList();

                var userRoleMatrix = new Dictionary<int, List<string>>();
                
                foreach (var user in activeUsers)
                {
                    // Use Id instead of UserId for TblCommanDto
                    var userRoleNames = await _roleService.GetUserRoleNamesAsync(user.Id);
                    userRoleMatrix[user.Id] = userRoleNames;
                }

                ViewBag.Users = activeUsers;
                ViewBag.Roles = activeRoles;
                ViewBag.UserRoleMatrix = userRoleMatrix;

                ViewData["Title"] = "Role Assignment Matrix";
                return View();
            }
            catch (Exception ex)
            {
                LogError(ex, "Error loading role assignment matrix");
                SetErrorMessage("Error loading assignment data. Please try again.");
                return RedirectToAction(nameof(Assignment));
            }
        }

        /// <summary>
        /// Display role statistics
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Statistics()
        {
            try
            {
                LogInfo("Loading role assignment statistics");

                var users = await _userService.GetAllAsync();
                var roles = await _roleService.GetAllRolesAsync();

                var stats = new RoleStatisticsViewModel
                {
                    TotalUsers = users.Count,
                    ActiveUsers = users.Count(u => u.IsActive == true),
                    TotalRoles = roles.Count,
                    ActiveRoles = roles.Count(r => r.IsActive == true),
                    RoleDistribution = new Dictionary<string, int>(),
                    UsersWithoutRoles = 0,
                    UsersWithMultipleRoles = 0
                };

                // Calculate statistics
                foreach (var role in roles.Where(r => r.IsActive == true))
                {
                    var roleCount = 0;
                    foreach (var user in users.Where(u => u.IsActive == true))
                    {
                        // Use Id instead of UserId for TblCommanDto
                        var userRoleNames = await _roleService.GetUserRoleNamesAsync(user.Id);
                        if (userRoleNames.Contains(role.RoleName))
                        {
                            roleCount++;
                        }
                    }
                    stats.RoleDistribution[role.RoleName] = roleCount;
                }

                foreach (var user in users.Where(u => u.IsActive == true))
                {
                    // Use Id instead of UserId for TblCommanDto
                    var userRoleNames = await _roleService.GetUserRoleNamesAsync(user.Id);
                    if (!userRoleNames.Any())
                    {
                        stats.UsersWithoutRoles++;
                    }
                    else if (userRoleNames.Count > 1)
                    {
                        stats.UsersWithMultipleRoles++;
                    }
                }

                ViewData["Title"] = "Role Assignment Statistics";
                return View(stats);
            }
            catch (Exception ex)
            {
                LogError(ex, "Error loading role assignment statistics");
                SetErrorMessage("Error loading statistics. Please try again.");
                return RedirectToAction(nameof(Assignment));
            }
        }

        /// <summary>
        /// Quick assign role to user via AJAX
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> QuickAssign(int userId, int roleId)
        {
            try
            {
                LogInfo("Quick assigning role - UserId: {UserId}, RoleId: {RoleId}", userId, roleId);

                var result = await _roleService.AssignRoleToUserAsync(userId, roleId);

                if (result)
                {
                    return Json(new { success = true, message = "Role assigned successfully" });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to assign role. Role might already be assigned." });
                }
            }
            catch (Exception ex)
            {
                LogError(ex, "Error in quick role assignment - UserId: {UserId}, RoleId: {RoleId}", userId, roleId);
                return Json(new { success = false, message = "Error assigning role" });
            }
        }

        /// <summary>
        /// Quick remove role from user via AJAX
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> QuickRemove(int userId, int roleId)
        {
            try
            {
                LogInfo("Quick removing role - UserId: {UserId}, RoleId: {RoleId}", userId, roleId);

                var result = await _roleService.RemoveRoleFromUserAsync(userId, roleId);

                if (result)
                {
                    return Json(new { success = true, message = "Role removed successfully" });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to remove role" });
                }
            }
            catch (Exception ex)
            {
                LogError(ex, "Error in quick role removal - UserId: {UserId}, RoleId: {RoleId}", userId, roleId);
                return Json(new { success = false, message = "Error removing role" });
            }
        }
    }

    /// <summary>
    /// ViewModel for role assignment statistics
    /// </summary>
    public class RoleStatisticsViewModel
    {
        public int TotalUsers { get; set; }
        public int ActiveUsers { get; set; }
        public int TotalRoles { get; set; }
        public int ActiveRoles { get; set; }
        public Dictionary<string, int> RoleDistribution { get; set; } = new();
        public int UsersWithoutRoles { get; set; }
        public int UsersWithMultipleRoles { get; set; }
    }
}