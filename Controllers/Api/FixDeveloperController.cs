using ChildApp_BRD.Data;
using ChildApp_BRD.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChildApp_BRD.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class FixDeveloperController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<FixDeveloperController> _logger;

        public FixDeveloperController(ApplicationDbContext context, ILogger<FixDeveloperController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpPost("fix-developer-role")]
        public async Task<IActionResult> FixDeveloperRole()
        {
            try
            {
                var result = new
                {
                    success = true,
                    message = "Developer role fixed successfully",
                    details = new List<string>()
                };

                // 1. Ensure Developer role exists
                var devRole = await _context.Roles.FirstOrDefaultAsync(r => r.RoleName == "Developer");
                if (devRole == null)
                {
                    devRole = new Role
                    {
                        RoleName = "Developer",
                        Description = "Full system access for development and testing",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.Roles.Add(devRole);
                    await _context.SaveChangesAsync();
                    result.details.Add("✅ Developer role created");
                }
                else
                {
                    result.details.Add("✅ Developer role already exists");
                }

                // 2. Get all menus
                var allMenus = await _context.Menus.Where(m => m.IsActive).ToListAsync();
                result.details.Add($"📋 Found {allMenus.Count} active menus");

                // 3. Grant full permissions to all menus
                int permissionsAdded = 0;
                int permissionsUpdated = 0;

                foreach (var menu in allMenus)
                {
                    var existingPermission = await _context.RoleMenus
                        .FirstOrDefaultAsync(rm => rm.RoleId == devRole.RoleId && rm.MenuId == menu.MenuId);

                    if (existingPermission == null)
                    {
                        var roleMenu = new RoleMenu
                        {
                            RoleId = devRole.RoleId,
                            MenuId = menu.MenuId,
                            CanView = true,
                            CanCreate = true,
                            CanEdit = true,
                            CanDelete = true,
                            IsActive = true
                        };
                        _context.RoleMenus.Add(roleMenu);
                        permissionsAdded++;
                    }
                    else
                    {
                        existingPermission.CanView = true;
                        existingPermission.CanCreate = true;
                        existingPermission.CanEdit = true;
                        existingPermission.CanDelete = true;
                        existingPermission.IsActive = true;
                        permissionsUpdated++;
                    }
                }

                await _context.SaveChangesAsync();
                result.details.Add($"🎯 Added {permissionsAdded} new permissions, updated {permissionsUpdated} existing permissions");

                // 4. Assign Developer role to user_id = 5 (test user)
                var testUser = await _context.Users.FirstOrDefaultAsync(u => u.UserId == 5);
                if (testUser != null)
                {
                    var existingUserRole = await _context.UserRoles
                        .FirstOrDefaultAsync(ur => ur.UserId == testUser.UserId && ur.RoleId == devRole.RoleId);

                    if (existingUserRole == null)
                    {
                        var userRole = new UserRole
                        {
                            UserId = testUser.UserId,
                            RoleId = devRole.RoleId,
                            IsActive = true
                        };
                        _context.UserRoles.Add(userRole);
                        await _context.SaveChangesAsync();
                        result.details.Add($"👤 Developer role assigned to user: {testUser.Username}");
                    }
                    else
                    {
                        existingUserRole.IsActive = true;
                        await _context.SaveChangesAsync();
                        result.details.Add($"👤 Developer role reactivated for user: {testUser.Username}");
                    }
                }

                // 5. Show final stats
                var totalPermissions = await _context.RoleMenus
                    .Where(rm => rm.Role.RoleName == "Developer" && rm.IsActive)
                    .CountAsync();

                result.details.Add($"🎉 SUCCESS: Developer role has {totalPermissions} menu permissions");
                result.details.Add("🔄 Please logout and login again to see all menus");

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fixing developer role");
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpGet("check-developer-status")]
        public async Task<IActionResult> CheckDeveloperStatus()
        {
            try
            {
                var devRole = await _context.Roles.FirstOrDefaultAsync(r => r.RoleName == "Developer");
                var totalMenus = await _context.Menus.Where(m => m.IsActive).CountAsync();
                var devPermissions = devRole != null ? 
                    await _context.RoleMenus.Where(rm => rm.RoleId == devRole.RoleId && rm.IsActive).CountAsync() : 0;
                var devUsers = devRole != null ?
                    await _context.UserRoles.Where(ur => ur.RoleId == devRole.RoleId && ur.IsActive).CountAsync() : 0;

                return Ok(new
                {
                    developerRoleExists = devRole != null,
                    totalMenus,
                    developerPermissions = devPermissions,
                    developerUsers = devUsers,
                    isComplete = devRole != null && devPermissions == totalMenus
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking developer status");
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
    }
}
