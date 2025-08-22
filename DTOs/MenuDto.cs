using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ChildApp_BRD.DTOs
{
    /// <summary>
    /// Menu Permission DTO
    /// </summary>
    public class MenuPermissionDto
    {
        public int Id { get; set; }
        public int MenuId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public bool CanView { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public bool CanCreate { get; set; }
    }

    /// <summary>
    /// Main DTO for Menu with enhanced structure
    /// </summary>
    public class MenuDto
    {
        public int Id { get; set; }
        public int MenuId { get; set; }
        public string MenuName { get; set; } = string.Empty;
        public string? MenuUrl { get; set; }
        public string? MenuIcon { get; set; }
        public int? ParentId { get; set; }
        public int? ParentMenuId { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public string CreatedAt { get; set; } = string.Empty;
        public string UpdatedAt { get; set; } = string.Empty;
        public List<MenuDto> SubMenus { get; set; } = new List<MenuDto>();
        public MenuPermissionDto? Permission { get; set; }

        // Constructor to ensure compatibility
        public MenuDto()
        {
            SubMenus = new List<MenuDto>();
        }
    }

    /// <summary>
    /// Create DTO for Menu
    /// </summary>
    public class CreateMenuDto
    {
        [Required]
        [StringLength(100)]
        public string MenuName { get; set; } = string.Empty;
        
        [StringLength(200)]
        public string? MenuUrl { get; set; }
        
        [StringLength(50)]
        public string? MenuIcon { get; set; }
        
        public int? ParentMenuId { get; set; }
        
        [Required]
        [Range(0, 999)]
        public int DisplayOrder { get; set; }
        
        [Required]
        public bool IsActive { get; set; } = true;
        
        public string CreatedAt { get; set; } = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        public string UpdatedAt { get; set; } = string.Empty;
    }

    /// <summary>
    /// Update DTO for Menu
    /// </summary>
    public class UpdateMenuDto
    {
        [Required]
        public int MenuId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string MenuName { get; set; } = string.Empty;
        
        [StringLength(200)]
        public string? MenuUrl { get; set; }
        
        [StringLength(50)]
        public string? MenuIcon { get; set; }
        
        public int? ParentMenuId { get; set; }
        
        [Required]
        [Range(0, 999)]
        public int DisplayOrder { get; set; }
        
        [Required]
        public bool IsActive { get; set; }
        
        [Required]
        public string CreatedAt { get; set; } = string.Empty;
        
        public string UpdatedAt { get; set; } = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
    }

    /// <summary>
    /// Menu tree structure for hierarchical display
    /// </summary>
    public class MenuTreeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Url { get; set; }
        public string? Icon { get; set; }
        public bool IsActive { get; set; }
        public List<MenuTreeDto> Children { get; set; } = new List<MenuTreeDto>();

        public MenuTreeDto()
        {
            Children = new List<MenuTreeDto>();
        }
    }
}
