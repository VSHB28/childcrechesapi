namespace ChildApp_BRD.DTOs;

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
    public string MenuName { get; set; } = string.Empty;
    public string? MenuUrl { get; set; }
    public int? ParentMenuId { get; set; }
    public int? MenuOrder { get; set; }
    public string? IconClass { get; set; }
    public bool IsActive { get; set; } = true;
}

public class UpdateMenuDto
{
    public string MenuName { get; set; } = string.Empty;
    public string? MenuUrl { get; set; }
    public int? ParentMenuId { get; set; }
    public int? MenuOrder { get; set; }
    public string? IconClass { get; set; }
    public bool IsActive { get; set; }
}
