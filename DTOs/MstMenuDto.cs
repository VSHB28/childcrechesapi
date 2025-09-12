namespace ChildApp_BRD.DTOs;

/// <summary>
/// DTO for Master Menu
/// </summary>
public class MstMenuDto
{
    public int MenuId { get; set; }
    public string? MenuName { get; set; }
    public string? MenuUrl { get; set; }
    public string? MenuIcon { get; set; }
    public int? DisplayOrder { get; set; }
    public int? ParentMenuId { get; set; }
    public bool? IsActive { get; set; }
    public DateTime? CreatedAt { get; set; }
    public int? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}

/// <summary>
/// DTO for creating new menu
/// </summary>
public class CreateMstMenuDto
{
    public string MenuName { get; set; } = string.Empty;
    public string? MenuUrl { get; set; }
    public string? MenuIcon { get; set; }
    public int? DisplayOrder { get; set; }
    public int? ParentMenuId { get; set; }
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// DTO for updating menu
/// </summary>
public class UpdateMstMenuDto
{
    public string? MenuName { get; set; }
    public string? MenuUrl { get; set; }
    public string? MenuIcon { get; set; }
    public int? DisplayOrder { get; set; }
    public int? ParentMenuId { get; set; }
    public bool? IsActive { get; set; }
}
