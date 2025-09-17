namespace ChildApp_BRD.DTOs;

public class RoleMenuDto
{
    public int RoleMenuId { get; set; }
    public int? MenuId { get; set; }
    public string? MenuName { get; set; }
    public string? MenuUrl { get; set; }
    public string? MenuIcon { get; set; }
    public int? DisplayOrder { get; set; }
    public int? ParentMenuId { get; set; }
    public int? RoleId { get; set; }
    public bool? CanView { get; set; }
    public bool? CanCreate { get; set; }
    public bool? CanEdit { get; set; }
    public bool? CanDelete { get; set; }
    public bool? IsActive { get; set; }
}

public class CreateRoleMenuDto
{
    public int MenuId { get; set; }
    public int RoleId { get; set; }
    public bool CanView { get; set; } = false;
    public bool CanCreate { get; set; } = false;
    public bool CanEdit { get; set; } = false;
    public bool CanDelete { get; set; } = false;
    public bool IsActive { get; set; } = true;
}

public class UpdateRoleMenuDto
{
    public bool CanView { get; set; }
    public bool CanCreate { get; set; }
    public bool CanEdit { get; set; }
    public bool CanDelete { get; set; }
    public bool IsActive { get; set; }
}

public class RoleMenuAssignmentDto
{
    public int RoleId { get; set; }
    public string? RoleName { get; set; }
    public List<MenuPermissionDto> MenuPermissions { get; set; } = new List<MenuPermissionDto>();
}

public class MenuPermissionDto
{
    public int MenuId { get; set; }
    public string? MenuName { get; set; }
    public string? MenuUrl { get; set; }
    public string? MenuIcon { get; set; }
    public int? DisplayOrder { get; set; }
    public int? ParentMenuId { get; set; }
    public bool IsAssigned { get; set; }
    public bool CanView { get; set; }
    public bool CanCreate { get; set; }
    public bool CanEdit { get; set; }
    public bool CanDelete { get; set; }
}

public class AssignMenusToRoleDto
{
    public int RoleId { get; set; }
    public List<MenuAssignmentDto> MenuAssignments { get; set; } = new List<MenuAssignmentDto>();
}

public class MenuAssignmentDto
{
    public int MenuId { get; set; }
    public bool CanView { get; set; }
    public bool CanCreate { get; set; }
    public bool CanEdit { get; set; }
    public bool CanDelete { get; set; }
}
