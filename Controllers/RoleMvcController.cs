using ChildApp_BRD.Controllers;
using ChildApp_BRD.DTOs;
using ChildApp_BRD.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ChildApp_BRD.Controllers
{
    /// <summary>
    /// Complete CRUD Controller for Role & Permission Management
    /// </summary>
    [Authorize(Roles = "Administrator,Developer")]
    public class RoleMvcController : BaseController
    {
        private new readonly IRoleService _roleService;
        private new readonly IMenuService _menuService;
        private readonly IUserService _userService;
        private new readonly ILogger<RoleMvcController> _logger;

        public RoleMvcController(
            IRoleService roleService, 
            IMenuService menuService,
            IUserService userService,
            ILogger<RoleMvcController> logger) 
            : base(logger, menuService)
        {
            _roleService = roleService;
            _menuService = menuService;
            _userService = userService;
            _logger = logger;
        }

        #region Role Management Views

        /// <summary>
        /// Display all roles with search and filter
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Index(string? search = null, bool? isActive = null)
        {
            try
            {
                LogInfo("Loading Role Management index - Search: {Search}, IsActive: {IsActive}", search ?? "none", isActive);

                var allRoles = await _roleService.GetAllRolesAsync();
                
                // Apply filters
                if (!string.IsNullOrEmpty(search))
                {
                    allRoles = allRoles.Where(r => 
                        r.RoleName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        (r.Description != null && r.Description.Contains(search, StringComparison.OrdinalIgnoreCase))
                    ).ToList();
                }

                if (isActive.HasValue)
                {
                    allRoles = allRoles.Where(r => r.IsActive == isActive.Value).ToList();
                }

                // Set ViewBag data
                ViewBag.Search = search;
                ViewBag.IsActive = isActive;
                ViewBag.TotalRoles = allRoles.Count;
                ViewBag.ActiveRoles = allRoles.Count(r => r.IsActive);
                ViewBag.InactiveRoles = allRoles.Count(r => !r.IsActive);

                ViewData["Title"] = "Role & Permission Management";
                ViewData["PageDescription"] = "Manage user roles and permissions";

                return View(allRoles);
            }
            catch (Exception ex)
            {
                LogError(ex, "Error loading Role Management index");
                SetErrorMessage("Error loading role data. Please try again.");
                return View(new List<RoleDto>());
            }
        }

        /// <summary>
        /// Display role details with assigned permissions
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                LogInfo("Loading role details for ID: {Id}", id);

                var role = await _roleService.GetRoleByIdAsync(id);
                if (role == null)
                {
                    SetErrorMessage("Role not found.");
                    return RedirectToAction(nameof(Index));
                }

                // Get role permissions
                var roleMenus = await _roleService.GetRoleMenusAsync(id);
                ViewBag.RoleMenus = roleMenus;

                ViewData["Title"] = $"Role Details - {role.RoleName}";
                return View(role);
            }
            catch (Exception ex)
            {
                LogError(ex, "Error loading role details for ID: {Id}", id);
                SetErrorMessage("Error loading role details. Please try again.");
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Display create role form
        /// </summary>
        [HttpGet]
        public IActionResult Create()
        {
            try
            {
                LogInfo("Loading role create form");

                ViewData["Title"] = "Create New Role";
                ViewData["PageDescription"] = "Add a new role to the system";

                return View(new CreateRoleDto());
            }
            catch (Exception ex)
            {
                LogError(ex, "Error loading role create form");
                SetErrorMessage("Error loading create form. Please try again.");
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Handle create role form submission
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateRoleDto createDto)
        {
            if (!ModelState.IsValid)
            {
                LogWarning("Role create form validation failed");
                return View(createDto);
            }

            try
            {
                LogInfo("Creating new role: {Name}", createDto.RoleName);

                var result = await _roleService.CreateRoleAsync(createDto);

                if (result)
                {
                    SetSuccessMessage($"Role '{createDto.RoleName}' created successfully!");
                    LogInfo("Role created successfully: {Name}", createDto.RoleName);
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    SetErrorMessage("Failed to create role. Role name might already exist.");
                    return View(createDto);
                }
            }
            catch (Exception ex)
            {
                LogError(ex, "Error creating role: {Name}", createDto.RoleName);
                ModelState.AddModelError("", "Error creating role. Please try again.");
                return View(createDto);
            }
        }

        /// <summary>
        /// Display edit role form
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                LogInfo("Loading role edit form for ID: {Id}", id);

                var role = await _roleService.GetRoleByIdAsync(id);
                if (role == null)
                {
                    SetErrorMessage("Role not found.");
                    return RedirectToAction(nameof(Index));
                }

                var updateDto = new UpdateRoleDto
                {
                    RoleId = role.RoleId,
                    RoleName = role.RoleName,
                    Description = role.Description,
                    IsActive = role.IsActive
                };

                ViewData["Title"] = $"Edit Role - {role.RoleName}";
                return View(updateDto);
            }
            catch (Exception ex)
            {
                LogError(ex, "Error loading role edit form for ID: {Id}", id);
                SetErrorMessage("Error loading role for editing. Please try again.");
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Handle edit role form submission
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdateRoleDto updateDto)
        {
            if (!ModelState.IsValid)
            {
                LogWarning("Role edit form validation failed for ID: {Id}", updateDto.RoleId);
                return View(updateDto);
            }

            try
            {
                LogInfo("Updating role - ID: {Id}, Name: {Name}", updateDto.RoleId, updateDto.RoleName);

                var result = await _roleService.UpdateRoleAsync(updateDto);

                if (result)
                {
                    SetSuccessMessage($"Role '{updateDto.RoleName}' updated successfully!");
                    LogInfo("Role updated successfully - ID: {Id}", updateDto.RoleId);
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    SetErrorMessage("Role not found or could not be updated. Role name might already exist.");
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (Exception ex)
            {
                LogError(ex, "Error updating role - ID: {Id}", updateDto.RoleId);
                ModelState.AddModelError("", "Error updating role. Please try again.");
                return View(updateDto);
            }
        }

        /// <summary>
        /// Display delete confirmation
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                LogInfo("Loading role delete confirmation for ID: {Id}", id);

                var role = await _roleService.GetRoleByIdAsync(id);
                if (role == null)
                {
                    SetErrorMessage("Role not found.");
                    return RedirectToAction(nameof(Index));
                }

                ViewData["Title"] = $"Delete Role - {role.RoleName}";
                return View(role);
            }
            catch (Exception ex)
            {
                LogError(ex, "Error loading role delete confirmation for ID: {Id}", id);
                SetErrorMessage("Error loading role for deletion. Please try again.");
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Handle delete confirmation
        /// </summary>
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                LogInfo("Deleting role - ID: {Id}", id);

                var result = await _roleService.DeleteRoleAsync(id);

                if (result)
                {
                    SetSuccessMessage("Role deleted successfully!");
                    LogInfo("Role deleted successfully - ID: {Id}", id);
                }
                else
                {
                    SetErrorMessage("Role not found or could not be deleted. It may be assigned to users.");
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                LogError(ex, "Error deleting role - ID: {Id}", id);
                SetErrorMessage("Error deleting role. Please try again.");
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Assign menus to role
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> AssignMenus(int id)
        {
            try
            {
                LogInfo("Loading menu assignment for role ID: {Id}", id);

                var role = await _roleService.GetRoleByIdAsync(id);
                if (role == null)
                {
                    SetErrorMessage("Role not found.");
                    return RedirectToAction(nameof(Index));
                }

                // Get all menus
                var allMenus = await _menuService.GetHierarchicalMenusAsync(GetCurrentUserId());

                // Get currently assigned menus
                var roleMenus = await _roleService.GetRoleMenusAsync(id);

                ViewBag.Role = role;
                ViewBag.AllMenus = allMenus;
                ViewBag.RoleMenus = roleMenus;

                ViewData["Title"] = $"Assign Menus - {role.RoleName}";
                return View();
            }
            catch (Exception ex)
            {
                LogError(ex, "Error loading menu assignment for role ID: {Id}", id);
                SetErrorMessage("Error loading menu assignment. Please try again.");
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Handle menu assignment form submission
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignMenus(int id, Dictionary<int, MenuPermissionDto> menuPermissions)
        {
            try
            {
                LogInfo("Processing menu assignments for role ID: {Id}", id);

                var role = await _roleService.GetRoleByIdAsync(id);
                if (role == null)
                {
                    SetErrorMessage("Role not found.");
                    return RedirectToAction(nameof(Index));
                }

                // Get existing role menus to compare
                var existingRoleMenus = await _roleService.GetRoleMenusAsync(id);

                // Process each menu permission
                foreach (var kvp in menuPermissions)
                {
                    var menuId = kvp.Key;
                    var permissions = kvp.Value;
                    var existingRoleMenu = existingRoleMenus.FirstOrDefault(rm => rm.MenuId == menuId);

                    // Only create/update role menu if at least one permission is granted
                    if (permissions.CanView || permissions.CanCreate || permissions.CanEdit || permissions.CanDelete)
                    {
                        var roleMenuDto = new CreateRoleMenuDto
                        {
                            RoleId = id,
                            MenuId = menuId,
                            CanView = permissions.CanView,
                            CanCreate = permissions.CanCreate,
                            CanEdit = permissions.CanEdit,
                            CanDelete = permissions.CanDelete,
                            IsActive = true
                        };

                        if (existingRoleMenu != null)
                        {
                            // Update existing role menu
                            var updateDto = new UpdateRoleMenuDto
                            {
                                RoleMenuId = existingRoleMenu.RoleMenuId,
                                RoleId = id,
                                MenuId = menuId,
                                CanView = permissions.CanView,
                                CanCreate = permissions.CanCreate,
                                CanEdit = permissions.CanEdit,
                                CanDelete = permissions.CanDelete,
                                IsActive = true
                            };
                            await _roleService.UpdateRoleMenuPermissionAsync(updateDto);
                        }
                        else
                        {
                            // Create new role menu
                            await _roleService.AssignMenuToRoleAsync(roleMenuDto);
                        }
                    }
                    else if (existingRoleMenu != null)
                    {
                        // Remove the role menu if no permissions are granted and it exists
                        await _roleService.RemoveMenuFromRoleAsync(existingRoleMenu.RoleMenuId);
                    }
                }

                SetSuccessMessage($"Menu assignments updated successfully for role '{role.RoleName}'!");
                LogInfo("Menu assignments updated successfully for role ID: {Id}", id);
                
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                LogError(ex, "Error processing menu assignments for role ID: {Id}", id);
                SetErrorMessage("Error updating menu assignments. Please try again.");
                return RedirectToAction(nameof(AssignMenus), new { id });
            }
        }

        #endregion

        #region API Endpoints

        /// <summary>
        /// API: Get all roles as JSON
        /// </summary>
        [HttpGet]
        [Route("api/roles/all")]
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
        /// API: Assign menu to role
        /// </summary>
        [HttpPost]
        [Route("api/roles/{roleId}/menus")]
        public async Task<IActionResult> AssignMenuToRole(int roleId, [FromBody] CreateRoleMenuDto roleMenuDto)
        {
            try
            {
                LogInfo("API: Assigning menu to role - RoleId: {RoleId}, MenuId: {MenuId}", roleId, roleMenuDto.MenuId);

                roleMenuDto.RoleId = roleId; // Ensure consistency
                var result = await _roleService.AssignMenuToRoleAsync(roleMenuDto);

                if (result)
                {
                    return SuccessResponse(null, "Menu assigned to role successfully");
                }
                else
                {
                    return ErrorResponse("Failed to assign menu to role. Assignment might already exist.");
                }
            }
            catch (Exception ex)
            {
                LogError(ex, "API: Error assigning menu to role - RoleId: {RoleId}", roleId);
                return ErrorResponse("Error assigning menu to role");
            }
        }

        #endregion
    }
}