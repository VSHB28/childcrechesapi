using ChildApp_BRD.DTOs;
using ChildApp_BRD.Interfaces;
using ChildApp_BRD.Services;

namespace ChildApp_BRD.Helpers
{
    public static class MenuHelper
    {
        /// <summary>
        /// Add sample menus to demonstrate functionality
        /// </summary>
        public static async Task AddSampleMenusAsync(IMenuService menuService)
        {
            var sampleMenus = new List<CreateMenuDto>
            {
                // Main menu item
                new CreateMenuDto
                {
                    MenuName = "Product Management",
                    MenuUrl = null, // Parent menu with no direct URL
                    MenuIcon = "bi bi-box",
                    DisplayOrder = 8,
                    ParentMenuId = null,
                    IsActive = true
                },
                
                // Sub-menu items
                new CreateMenuDto
                {
                    MenuName = "All Products",
                    MenuUrl = "/Products/Index",
                    MenuIcon = "bi bi-list",
                    DisplayOrder = 1,
                    ParentMenuId = null, // Will be set after parent is created
                    IsActive = true
                },
                
                new CreateMenuDto
                {
                    MenuName = "Add Product",
                    MenuUrl = "/Products/Create",
                    MenuIcon = "bi bi-plus-circle",
                    DisplayOrder = 2,
                    ParentMenuId = null, // Will be set after parent is created
                    IsActive = true
                },
                
                new CreateMenuDto
                {
                    MenuName = "Categories",
                    MenuUrl = "/Categories/Index",
                    MenuIcon = "bi bi-tags",
                    DisplayOrder = 3,
                    ParentMenuId = null, // Will be set after parent is created
                    IsActive = true
                },
                
                // Standalone menu
                new CreateMenuDto
                {
                    MenuName = "Help & Support",
                    MenuUrl = "/Help/Index",
                    MenuIcon = "bi bi-question-circle",
                    DisplayOrder = 9,
                    ParentMenuId = null,
                    IsActive = true
                }
            };

            // Adding sample menus
            
            foreach (var menu in sampleMenus)
            {
                var success = await menuService.AddMenuAsync(menu);
                if (success)
                {
                    // Menu added successfully
                }
                else
                {
                    // Failed to add menu
                }
            }
            
            // Sample menus addition completed
        }
        
        /// <summary>
        /// Add a single menu item
        /// </summary>
        public static async Task<bool> AddSingleMenuAsync(IMenuService menuService, string menuName, string? menuUrl, string? icon, int displayOrder, int? parentId = null)
        {
            var menuDto = new CreateMenuDto
            {
                MenuName = menuName,
                MenuUrl = menuUrl,
                MenuIcon = icon ?? "bi bi-circle",
                DisplayOrder = displayOrder,
                ParentMenuId = parentId,
                IsActive = true
            };

            var success = await menuService.AddMenuAsync(menuDto);
            if (success)
            {
                // Menu added successfully
            }
            else
            {
                // Failed to add menu
            }
            
            return success;
        }
    }
}
