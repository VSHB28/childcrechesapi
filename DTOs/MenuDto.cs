using System.ComponentModel.DataAnnotations;

namespace ChildCreches.DTOs;

public class MenuDto
{
    public int MenuId { get; set; }
    public string? MenuName { get; set; }
    public string? MenuUrl { get; set; }
    public int? ParentMenuId { get; set; }
    public int? MenuOrder { get; set; }
    public string? IconClass { get; set; }
    public bool? IsActive { get; set; }
}

public class CreateMenuDto
{
    [Required(ErrorMessage = "Menu name is required")]
    [StringLength(100, ErrorMessage = "Menu name cannot exceed 100 characters")]
    public string MenuName { get; set; } = string.Empty;
    
    [StringLength(200, ErrorMessage = "Menu URL cannot exceed 200 characters")]
    public string? MenuUrl { get; set; }
    
    public int? ParentMenuId { get; set; }
    
    [Range(0, 9999, ErrorMessage = "Menu order must be between 0 and 9999")]
    public int? MenuOrder { get; set; }
    
    [StringLength(50, ErrorMessage = "Icon class cannot exceed 50 characters")]
    public string? IconClass { get; set; }
    
    public bool IsActive { get; set; } = true;
}

public class UpdateMenuDto
{
    [Required(ErrorMessage = "Menu name is required")]
    [StringLength(100, ErrorMessage = "Menu name cannot exceed 100 characters")]
    public string MenuName { get; set; } = string.Empty;
    
    [StringLength(200, ErrorMessage = "Menu URL cannot exceed 200 characters")]
    public string? MenuUrl { get; set; }
    
    public int? ParentMenuId { get; set; }
    
    [Range(0, 9999, ErrorMessage = "Menu order must be between 0 and 9999")]
    public int? MenuOrder { get; set; }
    
    [StringLength(50, ErrorMessage = "Icon class cannot exceed 50 characters")]
    public string? IconClass { get; set; }
    
    public bool IsActive { get; set; }
}
