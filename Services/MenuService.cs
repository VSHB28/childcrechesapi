using ChildApp_BRD.DTOs;
using ChildApp_BRD.Interfaces;
using ChildApp_BRD.Data;
using ChildApp_BRD.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ChildApp_BRD.Services
{
    public class MenuService : IMenuService
    {
        private readonly IAccountService _accountService;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<MenuService> _logger;

        public MenuService(IAccountService accountService, ApplicationDbContext context, ILogger<MenuService> logger)
        {
            _accountService = accountService;
            _context = context;
            _logger = logger;
        }

         public async Task<List<MenuDto>> GetUserMenuslist(int userId)
        {
            try
            {
                // Get active user roles only
                var userRoles = await _context.UserRoles
                    .Where(ur => ur.UserId == userId && ur.IsActive)
                    .Select(ur => ur.RoleId)
                    .ToListAsync();

                if (!userRoles.Any())
                {
                    return GetDefaultMenuStructure();
                }

                // Check if user has Developer or Administrator role (active roles only)
                var roleNames = await _context.Roles
                    .Where(r => userRoles.Contains(r.RoleId) && r.IsActive)
                    .Select(r => r.RoleName)
                    .ToListAsync();

                bool isAdminOrDeveloper = roleNames.Any(rn =>
                    rn.Equals("Developer", StringComparison.OrdinalIgnoreCase) ||
                    rn.Equals("Administrator", StringComparison.OrdinalIgnoreCase));

                List<MenuDto> menus;

                if (isAdminOrDeveloper)
                {
                    // Developer and Administrator see all menus (active/inactive)
                    menus = await _context.Menus
                        .OrderBy(m => m.DisplayOrder)
                        .Select(m => new MenuDto
                        {
                            MenuId = m.MenuId,
                            MenuName = m.MenuName,
                            MenuUrl = m.MenuUrl,
                            MenuIcon = m.MenuIcon,
                            ParentMenuId = m.ParentMenuId,
                            DisplayOrder = m.DisplayOrder,
                            IsActive = m.IsActive
                        })
                        .ToListAsync();
                }
                else
                {
                    // Regular users see only menus assigned to their active roles and CanView=true
                    menus = await _context.RoleMenus
                        .Where(rm => userRoles.Contains(rm.RoleId) && rm.IsActive && rm.CanView)
                        .Select(rm => rm.Menu)
                        .Where(m => m.IsActive)
                        .Distinct()
                        .OrderBy(m => m.DisplayOrder)
                        .Select(m => new MenuDto
                        {
                            MenuId = m.MenuId,
                            MenuName = m.MenuName,
                            MenuUrl = m.MenuUrl,
                            MenuIcon = m.MenuIcon,
                            ParentMenuId = m.ParentMenuId,
                            DisplayOrder = m.DisplayOrder,
                            IsActive = m.IsActive
                        })
                        .ToListAsync();
                }

                return menus;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading user menus for user ID: {UserId}", userId);
                // Return default structure as fallback
                return GetDefaultMenuStructure();
            }
        }



        public async Task<List<MenuDto>> GetUserMenusAsync(int userId)
        {
            try
            {
                // If userId is 0 (guest/unauthenticated), return basic menus
                if (userId == 0)
                {
                    var guestMenus = await _context.Menus
                        .Where(m => m.IsActive == true && (m.MenuName == "Home" || m.MenuName == "Login"))
                        .OrderBy(m => m.DisplayOrder)
                        .Select(m => new MenuDto
                        {
                            MenuId = m.MenuId,
                            MenuName = m.MenuName,
                            MenuUrl = m.MenuUrl,
                            MenuIcon = m.MenuIcon,
                            ParentMenuId = m.ParentMenuId,
                            DisplayOrder = m.DisplayOrder,
                            IsActive = m.IsActive
                        })
                        .ToListAsync();

                    return guestMenus;
                }

                // Get user roles
                var userRoles = await _context.UserRoles
                    .Where(ur => ur.UserId == userId && ur.IsActive)
                    .Select(ur => ur.RoleId)
                    .ToListAsync();

                if (!userRoles.Any())
                {
                    return GetDefaultMenuStructure();
                }

                // Check if user has Developer or Administrator role
                var roleNames = await _context.Roles
                    .Where(r => userRoles.Contains(r.RoleId))
                    .Select(r => r.RoleName)
                    .ToListAsync();

                bool isAdminOrDeveloper = roleNames.Any(rn =>
                    rn.Equals("Developer", StringComparison.OrdinalIgnoreCase) ||
                    rn.Equals("Administrator", StringComparison.OrdinalIgnoreCase));

                List<MenuDto> menus;

                if (isAdminOrDeveloper)
                {
                    // Developer and Administrator see all menus
                    menus = await _context.Menus
                        .Where(m => m.IsActive == true)
                        .OrderBy(m => m.DisplayOrder)
                        .Select(m => new MenuDto
                        {
                            MenuId = m.MenuId,
                            MenuName = m.MenuName,
                            MenuUrl = m.MenuUrl,
                            MenuIcon = m.MenuIcon,
                            ParentMenuId = m.ParentMenuId,
                            DisplayOrder = m.DisplayOrder,
                            IsActive = m.IsActive
                        })
                        .ToListAsync();
                }
                else
                {
                    // Regular users see only menus assigned to their roles
                    menus = await _context.RoleMenus
                        .Where(rm => userRoles.Contains(rm.RoleId) && rm.IsActive && rm.CanView)
                        .Select(rm => rm.Menu)
                        .Where(m => m.IsActive)
                        .Distinct()
                        .OrderBy(m => m.DisplayOrder)
                        .Select(m => new MenuDto
                        {
                            MenuId = m.MenuId,
                            MenuName = m.MenuName,
                            MenuUrl = m.MenuUrl,
                            MenuIcon = m.MenuIcon,
                            ParentMenuId = m.ParentMenuId,
                            DisplayOrder = m.DisplayOrder,
                            IsActive = m.IsActive
                        })
                        .ToListAsync();
                }

                return menus;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading user menus for user ID: {UserId}", userId);
                // Return default structure as fallback
                return GetDefaultMenuStructure();
            }
        }

        public async Task<List<MenuDto>> GetHierarchicalMenusAsync(int userId)
        {
            try
            {
                var allMenus = await GetUserMenusAsync(userId);
                return BuildMenuHierarchy(allMenus);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error building menu hierarchy for user ID: {UserId}", userId);
                return GetDefaultMenuStructure();
            }
        }

        public async Task<bool> AddMenuAsync(CreateMenuDto menuDto)
        {
            try
            {
                var menu = new Menu
                {
                    MenuName = menuDto.MenuName,
                    MenuUrl = menuDto.MenuUrl,
                    MenuIcon = menuDto.MenuIcon,
                    ParentMenuId = menuDto.ParentMenuId,
                    DisplayOrder = menuDto.DisplayOrder,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Menus.Add(menu);
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Menu '{MenuName}' added successfully with ID: {MenuId}", menu.MenuName, menu.MenuId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding menu: {@MenuDto}", menuDto);
                return false;
            }
        }

        private List<MenuDto> BuildMenuHierarchy(List<MenuDto> flatMenus)
        {
            var parentMenus = flatMenus
                .Where(m => m.ParentMenuId == null)
                .OrderBy(m => m.DisplayOrder)
                .ToList();

            foreach (var parentMenu in parentMenus)
            {
                parentMenu.SubMenus = flatMenus
                    .Where(m => m.ParentMenuId == parentMenu.MenuId)
                    .OrderBy(m => m.DisplayOrder)
                    .ToList();
            }

            return parentMenus;
        }

        public async Task EnsureDefaultMenusExistAsync()
        {
            try
            {
                _logger.LogInformation("Ensuring default menus exist in database");
                
                // Check if any menus exist
                var existingMenuCount = await _context.Menus.CountAsync();
                if (existingMenuCount > 0)
                {
                    _logger.LogInformation("Menus already exist in database, skipping creation");
                    await EnsureDefaultRolesExistAsync(); // Ensure roles exist
                    await EnsureRoleMenuExistsAsync(); // Ensure role menu exists for existing installations
                    return;
                }

                await EnsureDefaultRolesExistAsync(); // Ensure roles exist first

                // Create default menu structure
                var defaultMenus = new List<Menu>
                {
                    // Dashboard
                    new Menu
                    {
                        MenuName = "Dashboard",
                        MenuUrl = "/Home/Index",
                        MenuIcon = "bi bi-speedometer2",
                        DisplayOrder = 1,
                        ParentMenuId = null,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    
                    // User Management (Parent)
                    new Menu
                    {
                        MenuName = "User Management",
                        MenuUrl = null,
                        MenuIcon = "bi bi-people",
                        DisplayOrder = 2,
                        ParentMenuId = null,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    
                    // Reports (Parent)
                    new Menu
                    {
                        MenuName = "Reports",
                        MenuUrl = null,
                        MenuIcon = "bi bi-bar-chart",
                        DisplayOrder = 3,
                        ParentMenuId = null,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    
                    // Menu Management
                    new Menu
                    {
                        MenuName = "Menu Management",
                        MenuUrl = "/MenuMvc/Index",
                        MenuIcon = "bi bi-menu-button-wide",
                        DisplayOrder = 4,
                        ParentMenuId = null,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    
                    // Role Management
                    new Menu
                    {
                        MenuName = "Role Management",
                        MenuUrl = "/RoleMvc/Index",
                        MenuIcon = "bi bi-shield-exclamation",
                        DisplayOrder = 5,
                        ParentMenuId = null,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    
                    // Settings
                    new Menu
                    {
                        MenuName = "Settings",
                        MenuUrl = "/Home/Settings",
                        MenuIcon = "bi bi-gear",
                        DisplayOrder = 6,
                        ParentMenuId = null,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    
                    // API Docs
                    new Menu
                    {
                        MenuName = "API Docs",
                        MenuUrl = "/swagger-ui",
                        MenuIcon = "bi bi-code-square",
                        DisplayOrder = 7,
                        ParentMenuId = null,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    
                    // Privacy
                    new Menu
                    {
                        MenuName = "Privacy",
                        MenuUrl = "/Home/Privacy",
                        MenuIcon = "bi bi-shield-lock",
                        DisplayOrder = 8,
                        ParentMenuId = null,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    }
                };

                // Add menus to context
                await _context.Menus.AddRangeAsync(defaultMenus);
                await _context.SaveChangesAsync();

                // Get the parent menu IDs for creating sub-menus
                var userManagementMenu = await _context.Menus
                    .FirstAsync(m => m.MenuName == "User Management");
                var reportsMenu = await _context.Menus
                    .FirstAsync(m => m.MenuName == "Reports");

                // Create sub-menus
                var subMenus = new List<Menu>
                {
                    // User Management sub-menus
                    new Menu
                    {
                        MenuName = "All Users",
                        MenuUrl = "/Home/Users",
                        MenuIcon = "bi bi-person-lines-fill",
                        DisplayOrder = 1,
                        ParentMenuId = userManagementMenu.MenuId,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    new Menu
                    {
                        MenuName = "Add User",
                        MenuUrl = "#",
                        MenuIcon = "bi bi-person-plus",
                        DisplayOrder = 2,
                        ParentMenuId = userManagementMenu.MenuId,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    new Menu
                    {
                        MenuName = "Roles & Permissions",
                        MenuUrl = "/RoleMvc/Index",
                        MenuIcon = "bi bi-shield-check",
                        DisplayOrder = 3,
                        ParentMenuId = userManagementMenu.MenuId,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    
                    // Reports sub-menus
                    new Menu
                    {
                        MenuName = "Analytics",
                        MenuUrl = "/Home/Reports",
                        MenuIcon = "bi bi-graph-up",
                        DisplayOrder = 1,
                        ParentMenuId = reportsMenu.MenuId,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    new Menu
                    {
                        MenuName = "User Reports",
                        MenuUrl = "#",
                        MenuIcon = "bi bi-file-earmark-text",
                        DisplayOrder = 2,
                        ParentMenuId = reportsMenu.MenuId,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    new Menu
                    {
                        MenuName = "Export Data",
                        MenuUrl = "#",
                        MenuIcon = "bi bi-download",
                        DisplayOrder = 3,
                        ParentMenuId = reportsMenu.MenuId,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    }
                };

                await _context.Menus.AddRangeAsync(subMenus);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Default menu structure created successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error ensuring default menus exist");
                throw;
            }
        }

        private List<MenuDto> GetDefaultMenuStructure()
        {
            // Fallback menu structure if database loading fails
            return new List<MenuDto>
            {
                new MenuDto
                {
                    MenuId = 1,
                    MenuName = "Dashboard",
                    MenuUrl = "/Home/Index",
                    MenuIcon = "bi bi-speedometer2",
                    DisplayOrder = 1,
                    IsActive = true,
                    SubMenus = new List<MenuDto>()
                },
                new MenuDto
                {
                    MenuId = 2,
                    MenuName = "User Management",
                    MenuUrl = "#",
                    MenuIcon = "bi bi-people",
                    DisplayOrder = 2,
                    IsActive = true,
                    SubMenus = new List<MenuDto>
                    {
                        new MenuDto
                        {
                            MenuId = 21,
                            MenuName = "All Users",
                            MenuUrl = "/Home/Users",
                            MenuIcon = "bi bi-person-lines-fill",
                            ParentMenuId = 2,
                            DisplayOrder = 1,
                            IsActive = true
                        },
                        new MenuDto
                        {
                            MenuId = 22,
                            MenuName = "Add User",
                            MenuUrl = "/AccountMvc/Register",
                            MenuIcon = "bi bi-person-plus",
                            ParentMenuId = 2,
                            DisplayOrder = 2,
                            IsActive = true
                        },
                        new MenuDto
                        {
                            MenuId = 23,
                            MenuName = "Roles & Permissions",
                            MenuUrl = "#",
                            MenuIcon = "bi bi-shield-check",
                            ParentMenuId = 2,
                            DisplayOrder = 3,
                            IsActive = true
                        }
                    }
                },
                new MenuDto
                {
                    MenuId = 3,
                    MenuName = "Reports",
                    MenuUrl = "#",
                    MenuIcon = "bi bi-bar-chart",
                    DisplayOrder = 3,
                    IsActive = true,
                    SubMenus = new List<MenuDto>
                    {
                        new MenuDto
                        {
                            MenuId = 31,
                            MenuName = "Analytics",
                            MenuUrl = "/Home/Reports",
                            MenuIcon = "bi bi-graph-up",
                            ParentMenuId = 3,
                            DisplayOrder = 1,
                            IsActive = true
                        },
                        new MenuDto
                        {
                            MenuId = 32,
                            MenuName = "User Reports",
                            MenuUrl = "#",
                            MenuIcon = "bi bi-file-earmark-text",
                            ParentMenuId = 3,
                            DisplayOrder = 2,
                            IsActive = true
                        },
                        new MenuDto
                        {
                            MenuId = 33,
                            MenuName = "Export Data",
                            MenuUrl = "#",
                            MenuIcon = "bi bi-download",
                            ParentMenuId = 3,
                            DisplayOrder = 3,
                            IsActive = true
                        }
                    }
                },
                new MenuDto
                {
                    MenuId = 4,
                    MenuName = "Menu Management",
                    MenuUrl = "/MenuMvc/Index",
                    MenuIcon = "bi bi-menu-button-wide",
                    DisplayOrder = 4,
                    IsActive = true,
                    SubMenus = new List<MenuDto>()
                },
                new MenuDto
                {
                    MenuId = 5,
                    MenuName = "Settings",
                    MenuUrl = "/Home/Settings",
                    MenuIcon = "bi bi-gear",
                    DisplayOrder = 5,
                    IsActive = true,
                    SubMenus = new List<MenuDto>()
                },
                new MenuDto
                {
                    MenuId = 6,
                    MenuName = "API Docs",
                    MenuUrl = "/swagger-ui",
                    MenuIcon = "bi bi-code-square",
                    DisplayOrder = 6,
                    IsActive = true,
                    SubMenus = new List<MenuDto>()
                },
                new MenuDto
                {
                    MenuId = 7,
                    MenuName = "Privacy",
                    MenuUrl = "/Home/Privacy",
                    MenuIcon = "bi bi-shield-lock",
                    DisplayOrder = 7,
                    IsActive = true,
                    SubMenus = new List<MenuDto>()
                }
            };
        }

        public async Task<MenuDto?> GetMenuByIdAsync(int menuId)
        {
            try
            {
                var menu = await _context.Menus
                    .Where(m => m.MenuId == menuId)
                    .Select(m => new MenuDto
                    {
                        MenuId = m.MenuId,
                        MenuName = m.MenuName,
                        MenuUrl = m.MenuUrl,
                        MenuIcon = m.MenuIcon,
                        ParentMenuId = m.ParentMenuId,
                        DisplayOrder = m.DisplayOrder,
                        IsActive = m.IsActive,
                        CreatedAt = m.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"),
                        UpdatedAt = m.UpdatedAt.HasValue ? m.UpdatedAt.Value.ToString("yyyy-MM-dd HH:mm:ss") : ""
                    })
                    .FirstOrDefaultAsync();

                return menu;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading menu by ID: {MenuId}", menuId);
                return null;
            }
        }

        public async Task<bool> UpdateMenuAsync(UpdateMenuDto menuDto)
        {
            try
            {
                var existingMenu = await _context.Menus.FindAsync(menuDto.MenuId);
                if (existingMenu == null)
                {
                    _logger.LogWarning("Menu not found for update: {MenuId}", menuDto.MenuId);
                    return false;
                }

                // Update properties
                existingMenu.MenuName = menuDto.MenuName;
                existingMenu.MenuUrl = menuDto.MenuUrl;
                existingMenu.MenuIcon = menuDto.MenuIcon;
                existingMenu.ParentMenuId = menuDto.ParentMenuId;
                existingMenu.DisplayOrder = menuDto.DisplayOrder;
                existingMenu.IsActive = menuDto.IsActive;
                existingMenu.UpdatedAt = DateTime.UtcNow;

                _context.Menus.Update(existingMenu);
                var result = await _context.SaveChangesAsync();

                _logger.LogInformation("Menu updated successfully: {MenuId}", menuDto.MenuId);
                return result > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating menu: {MenuId}", menuDto.MenuId);
                return false;
            }
        }

        public async Task<bool> DeleteMenuAsync(int menuId)
        {
            try
            {
                var menu = await _context.Menus.FindAsync(menuId);
                if (menu == null)
                {
                    _logger.LogWarning("Menu not found for deletion: {MenuId}", menuId);
                    return false;
                }

                // Check if menu has child menus
                var hasChildren = await _context.Menus.AnyAsync(m => m.ParentMenuId == menuId);
                if (hasChildren)
                {
                    _logger.LogWarning("Cannot delete menu with child menus: {MenuId}", menuId);
                    return false;
                }

                _context.Menus.Remove(menu);
                var result = await _context.SaveChangesAsync();

                _logger.LogInformation("Menu deleted successfully: {MenuId}", menuId);
                return result > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting menu: {MenuId}", menuId);
                return false;
            }
        }

        // Role-based permission methods
        public async Task<bool> HasPermissionAsync(int userId, int menuId, string permission)
        {
            try
            {
                // Get user roles
                var userRoles = await _context.UserRoles
                    .Where(ur => ur.UserId == userId && ur.IsActive)
                    .Select(ur => ur.RoleId)
                    .ToListAsync();

                if (!userRoles.Any())
                    return false;

                // Check if user has Developer or Administrator role (full access)
                var roleNames = await _context.Roles
                    .Where(r => userRoles.Contains(r.RoleId))
                    .Select(r => r.RoleName)
                    .ToListAsync();

                bool isAdminOrDeveloper = roleNames.Any(rn => 
                    rn.Equals("Developer", StringComparison.OrdinalIgnoreCase) || 
                    rn.Equals("Administrator", StringComparison.OrdinalIgnoreCase));

                if (isAdminOrDeveloper)
                    return true;

                // Check specific permission for regular users
                bool hasPermission = false;
                var roleMenus = await _context.RoleMenus
                    .Where(rm => userRoles.Contains(rm.RoleId) && rm.MenuId == menuId && rm.IsActive)
                    .ToListAsync();

                foreach (var rm in roleMenus)
                {
                    hasPermission = permission.ToLower() switch
                    {
                        "view" => rm.CanView,
                        "create" => rm.CanCreate,
                        "edit" => rm.CanEdit,
                        "delete" => rm.CanDelete,
                        _ => false
                    };

                    if (hasPermission)
                        break;
                }

                return hasPermission;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking permission for user {UserId}, menu {MenuId}, permission {Permission}", userId, menuId, permission);
                return false;
            }
        }

        public async Task<bool> IsUserInRoleAsync(int userId, string roleName)
        {
            try
            {
                return await _context.UserRoles
                    .Join(_context.Roles, ur => ur.RoleId, r => r.RoleId, (ur, r) => new { ur, r })
                    .AnyAsync(x => x.ur.UserId == userId && 
                                   x.ur.IsActive && 
                                   x.r.IsActive && 
                                   x.r.RoleName.Equals(roleName, StringComparison.OrdinalIgnoreCase));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if user {UserId} is in role {RoleName}", userId, roleName);
                return false;
            }
        }

        public async Task<List<string>> GetUserRolesAsync(int userId)
        {
            try
            {
                return await _context.UserRoles
                    .Where(ur => ur.UserId == userId && ur.IsActive)
                    .Join(_context.Roles, ur => ur.RoleId, r => r.RoleId, (ur, r) => r.RoleName)
                    .Where(roleName => !string.IsNullOrEmpty(roleName))
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting roles for user {UserId}", userId);
                return new List<string>();
            }
        }

        public async Task<bool> EnsureRoleMenuExistsAsync()
        {
            try
            {
                // Check if Role Management menu already exists
                var existingRoleMenu = await _context.Menus
                    .FirstOrDefaultAsync(m => m.MenuName == "Role Management");

                if (existingRoleMenu == null)
                {
                    // Add Role Management menu
                    var roleMenu = new Menu
                    {
                        MenuName = "Role Management",
                        MenuUrl = "/RoleMvc/Index",
                        MenuIcon = "bi bi-shield-exclamation",
                        DisplayOrder = 5,
                        ParentMenuId = null,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    };

                    await _context.Menus.AddAsync(roleMenu);
                    await _context.SaveChangesAsync();
                    
                    _logger.LogInformation("Role Management menu added successfully");
                }

                // Update the "Roles & Permissions" submenu URL if it's still pointing to "#"
                var rolesSubmenu = await _context.Menus
                    .FirstOrDefaultAsync(m => m.MenuName == "Roles & Permissions");

                if (rolesSubmenu != null && rolesSubmenu.MenuUrl == "#")
                {
                    rolesSubmenu.MenuUrl = "/RoleMvc/Index";
                    rolesSubmenu.UpdatedAt = DateTime.UtcNow;
                    await _context.SaveChangesAsync();
                    
                    _logger.LogInformation("Roles & Permissions submenu URL updated");
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error ensuring role menu exists");
                return false;
            }
        }

        private async Task EnsureDefaultRolesExistAsync()
        {
            try
            {
                _logger.LogInformation("Ensuring default roles exist in database");
                
                // Check if any roles exist
                var existingRoleCount = await _context.Roles.CountAsync();
                if (existingRoleCount > 0)
                {
                    _logger.LogInformation("Roles already exist in database, skipping creation");
                    return;
                }

                // Create default roles
                var defaultRoles = new List<Role>
                {
                    new Role
                    {
                        RoleName = "Developer",
                        Description = "Full system access with all permissions",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new Role
                    {
                        RoleName = "Administrator", 
                        Description = "Administrative access with management permissions",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new Role
                    {
                        RoleName = "User",
                        Description = "Standard user access with limited permissions",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    }
                };

                _context.Roles.AddRange(defaultRoles);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Default roles created successfully: Developer, Administrator, User");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating default roles");
            }
        }
    }
}
