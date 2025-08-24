using ChildApp_BRD.Controllers;
using ChildApp_BRD.DTOs;
using ChildApp_BRD.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ChildApp_BRD.Controllers
{
    /// <summary>
    /// Complete CRUD Controller for Menu Management with Modern UI
    /// </summary>
    [Authorize(Roles = "Administrator,Developer")]
    public class MenuMvcController : BaseController
    {
        private new readonly IMenuService _menuService;
        private new readonly ILogger<MenuMvcController> _logger;

        public MenuMvcController(IMenuService menuService, ILogger<MenuMvcController> logger) 
            : base(logger, menuService)
        {
            _menuService = menuService;
            _logger = logger;
        }

        #region Views - CRUD Operations

        /// <summary>
        /// Display all menus with hierarchical structure
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Index(string? search = null, bool? isActive = null)
        {
            try
            {
                LogInfo("Loading Menu Management index - Search: {Search}, IsActive: {IsActive}", search ?? "none", isActive);

                // Get all menus for the current user (admin users will see all menus)
                var userId = GetCurrentUserId();
                var allMenus = await _menuService.GetHierarchicalMenusAsync(userId);
                
                // Apply filters
                if (!string.IsNullOrEmpty(search))
                {
                    allMenus = allMenus.Where(m => 
                        m.MenuName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        (m.MenuUrl != null && m.MenuUrl.Contains(search, StringComparison.OrdinalIgnoreCase)) ||
                        m.SubMenus.Any(sub => sub.MenuName.Contains(search, StringComparison.OrdinalIgnoreCase))
                    ).ToList();
                }

                if (isActive.HasValue)
                {
                    allMenus = allMenus.Where(m => m.IsActive == isActive.Value).ToList();
                }

                // Set ViewBag data
                ViewBag.Search = search;
                ViewBag.IsActive = isActive;
                ViewBag.TotalMenus = allMenus.Count;
                ViewBag.ActiveMenus = allMenus.Count(m => m.IsActive);
                ViewBag.InactiveMenus = allMenus.Count(m => !m.IsActive);

                ViewData["Title"] = "Menu Management";
                ViewData["PageDescription"] = "Manage dynamic menu structure and permissions";

                return View(allMenus);
            }
            catch (Exception ex)
            {
                LogError(ex, "Error loading Menu Management index");
                SetErrorMessage("Error loading menu data. Please try again.");
                return View(new List<MenuDto>());
            }
        }

        /// <summary>
        /// Display menu details
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                LogInfo("Loading menu details for ID: {Id}", id);

                var menu = await _menuService.GetMenuByIdAsync(id);
                if (menu == null)
                {
                    SetErrorMessage("Menu not found.");
                    return RedirectToAction(nameof(Index));
                }

                ViewData["Title"] = $"Menu Details - {menu.MenuName}";
                return View(menu);
            }
            catch (Exception ex)
            {
                LogError(ex, "Error loading menu details for ID: {Id}", id);
                SetErrorMessage("Error loading menu details. Please try again.");
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Display create menu form
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            try
            {
                LogInfo("Loading menu create form");

                await SetupParentMenuDropdown();
                ViewData["Title"] = "Create New Menu";
                ViewData["PageDescription"] = "Add a new menu item to the system";

                return View(new CreateMenuDto());
            }
            catch (Exception ex)
            {
                LogError(ex, "Error loading menu create form");
                SetErrorMessage("Error loading create form. Please try again.");
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Handle create menu form submission
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMenuDto createDto)
        {
            if (!ModelState.IsValid)
            {
                LogWarning("Menu create form validation failed");
                await SetupParentMenuDropdown();
                return View(createDto);
            }

            try
            {
                LogInfo("Creating new menu: {Name}", createDto.MenuName);

                var result = await _menuService.AddMenuAsync(createDto);

                if (result)
                {
                    SetSuccessMessage($"Menu '{createDto.MenuName}' created successfully!");
                    LogInfo("Menu created successfully: {Name}", createDto.MenuName);
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    SetErrorMessage("Failed to create menu. Please try again.");
                    await SetupParentMenuDropdown();
                    return View(createDto);
                }
            }
            catch (Exception ex)
            {
                LogError(ex, "Error creating menu: {Name}", createDto.MenuName);
                ModelState.AddModelError("", "Error creating menu. Please try again.");
                await SetupParentMenuDropdown();
                return View(createDto);
            }
        }

        /// <summary>
        /// Display edit menu form
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                LogInfo("Loading menu edit form for ID: {Id}", id);

                var menu = await _menuService.GetMenuByIdAsync(id);
                if (menu == null)
                {
                    SetErrorMessage("Menu not found.");
                    return RedirectToAction(nameof(Index));
                }

                var updateDto = new UpdateMenuDto
                {
                    MenuId = menu.MenuId,
                    MenuName = menu.MenuName,
                    MenuUrl = menu.MenuUrl,
                    MenuIcon = menu.MenuIcon,
                    ParentMenuId = menu.ParentMenuId,
                    DisplayOrder = menu.DisplayOrder,
                    IsActive = menu.IsActive,
                    CreatedAt = menu.CreatedAt,
                    UpdatedAt = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")
                };

                await SetupParentMenuDropdown(menu.MenuId);
                ViewData["Title"] = $"Edit Menu - {menu.MenuName}";
                
                return View(updateDto);
            }
            catch (Exception ex)
            {
                LogError(ex, "Error loading menu edit form for ID: {Id}", id);
                SetErrorMessage("Error loading menu for editing. Please try again.");
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Handle edit menu form submission
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdateMenuDto updateDto)
        {
            if (!ModelState.IsValid)
            {
                LogWarning("Menu edit form validation failed for ID: {Id}", updateDto.MenuId);
                await SetupParentMenuDropdown(updateDto.MenuId);
                return View(updateDto);
            }

            try
            {
                LogInfo("Updating menu - ID: {Id}, Name: {Name}", updateDto.MenuId, updateDto.MenuName);

                var result = await _menuService.UpdateMenuAsync(updateDto);

                if (result)
                {
                    SetSuccessMessage($"Menu '{updateDto.MenuName}' updated successfully!");
                    LogInfo("Menu updated successfully - ID: {Id}", updateDto.MenuId);
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    SetErrorMessage("Menu not found or could not be updated.");
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (Exception ex)
            {
                LogError(ex, "Error updating menu - ID: {Id}", updateDto.MenuId);
                ModelState.AddModelError("", "Error updating menu. Please try again.");
                await SetupParentMenuDropdown(updateDto.MenuId);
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
                LogInfo("Loading menu delete confirmation for ID: {Id}", id);

                var menu = await _menuService.GetMenuByIdAsync(id);
                if (menu == null)
                {
                    SetErrorMessage("Menu not found.");
                    return RedirectToAction(nameof(Index));
                }

                ViewData["Title"] = $"Delete Menu - {menu.MenuName}";
                return View(menu);
            }
            catch (Exception ex)
            {
                LogError(ex, "Error loading menu delete confirmation for ID: {Id}", id);
                SetErrorMessage("Error loading menu for deletion. Please try again.");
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
                LogInfo("Deleting menu - ID: {Id}", id);

                var result = await _menuService.DeleteMenuAsync(id);

                if (result)
                {
                    SetSuccessMessage("Menu deleted successfully!");
                    LogInfo("Menu deleted successfully - ID: {Id}", id);
                }
                else
                {
                    SetErrorMessage("Menu not found or could not be deleted. It may have child menus.");
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                LogError(ex, "Error deleting menu - ID: {Id}", id);
                SetErrorMessage("Error deleting menu. Please try again.");
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Display menu hierarchy for better visualization
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Hierarchy()
        {
            try
            {
                LogInfo("Loading menu hierarchy view");

                var userId = GetCurrentUserId();
                LogInfo($"Current user ID: {userId}");
                
                var allMenus = await _menuService.GetHierarchicalMenusAsync(userId);
                LogInfo($"Retrieved {allMenus.Count} menus for hierarchy");
                
                ViewData["Title"] = "Menu Hierarchy";
                ViewData["PageDescription"] = "Visual representation of menu structure";
                
                return View(allMenus);
            }
            catch (Exception ex)
            {
                LogError(ex, "Error loading menu hierarchy");
                SetErrorMessage("Error loading menu hierarchy. Please try again.");
                return RedirectToAction(nameof(Index));
            }
        }

        #endregion

        #region API Endpoints

        /// <summary>
        /// API: Get all menus as JSON
        /// </summary>
        [HttpGet]
        [Route("api/menus/all")]
        public async Task<IActionResult> GetAllMenus()
        {
            try
            {
                LogInfo("API: Getting all menus");
                var userId = GetCurrentUserId();
                var menus = await _menuService.GetHierarchicalMenusAsync(userId);
                return SuccessResponse(menus, "Menus retrieved successfully");
            }
            catch (Exception ex)
            {
                LogError(ex, "API: Error retrieving all menus");
                return ErrorResponse("Error loading menus");
            }
        }

        /// <summary>
        /// API: Toggle menu active status
        /// </summary>
        [HttpPost]
        [Route("api/menus/{id}/toggle-status")]
        public async Task<IActionResult> ToggleMenuStatus(int id)
        {
            try
            {
                LogInfo("API: Toggling menu status for ID: {Id}", id);

                var menu = await _menuService.GetMenuByIdAsync(id);
                if (menu == null)
                {
                    return ErrorResponse("Menu not found", null, 404);
                }

                var updateDto = new UpdateMenuDto
                {
                    MenuId = menu.MenuId,
                    MenuName = menu.MenuName,
                    MenuUrl = menu.MenuUrl,
                    MenuIcon = menu.MenuIcon,
                    ParentMenuId = menu.ParentMenuId,
                    DisplayOrder = menu.DisplayOrder,
                    IsActive = !menu.IsActive, // Toggle status
                    CreatedAt = menu.CreatedAt,
                    UpdatedAt = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")
                };

                var result = await _menuService.UpdateMenuAsync(updateDto);

                if (result)
                {
                    return SuccessResponse(new { 
                        menuId = id, 
                        newStatus = updateDto.IsActive,
                        statusText = updateDto.IsActive ? "Active" : "Inactive"
                    }, $"Menu status changed to {(updateDto.IsActive ? "Active" : "Inactive")}");
                }
                else
                {
                    return ErrorResponse("Failed to update menu status");
                }
            }
            catch (Exception ex)
            {
                LogError(ex, "API: Error toggling menu status for ID: {Id}", id);
                return ErrorResponse("Error updating menu status");
            }
        }

        /// <summary>
        /// API: Get menu statistics
        /// </summary>
        [HttpGet]
        [Route("api/menus/stats")]
        public async Task<IActionResult> GetMenuStats()
        {
            try
            {
                var userId = GetCurrentUserId();
                var allMenus = await _menuService.GetHierarchicalMenusAsync(userId);
                
                var stats = new
                {
                    total = allMenus.Count,
                    active = allMenus.Count(m => m.IsActive),
                    inactive = allMenus.Count(m => !m.IsActive)
                };

                return Json(stats);
            }
            catch (Exception ex)
            {
                LogError(ex, "API: Error getting menu stats");
                return Json(new { total = 0, active = 0, inactive = 0 });
            }
        }

        #endregion

        #region Helper Methods

        /// <summary>
        /// Setup parent menu dropdown for create/edit forms
        /// </summary>
        private async Task SetupParentMenuDropdown(int? excludeMenuId = null)
        {
            try
            {
                var userId = GetCurrentUserId();
                var allMenus = await _menuService.GetHierarchicalMenusAsync(userId);
                var parentMenuOptions = new List<SelectListItem>
                {
                    new SelectListItem { Value = "", Text = "-- No Parent (Top Level) --", Selected = true }
                };

                foreach (var menu in allMenus.Where(m => m.MenuId != excludeMenuId))
                {
                    parentMenuOptions.Add(new SelectListItem 
                    { 
                        Value = menu.MenuId.ToString(), 
                        Text = menu.MenuName 
                    });
                }

                ViewBag.ParentMenus = parentMenuOptions;
            }
            catch (Exception ex)
            {
                LogError(ex, "Error setting up parent menu dropdown");
                ViewBag.ParentMenus = new List<SelectListItem>
                {
                    new SelectListItem { Value = "", Text = "-- No Parent (Top Level) --", Selected = true }
                };
            }
        }

        #endregion
    }

    /// <summary>
    /// DTO for menu reordering
    /// </summary>
    public class MenuReorderDto
    {
        public int MenuId { get; set; }
        public int NewOrder { get; set; }
    }
}