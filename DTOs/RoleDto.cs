namespace ChildApp_BRD.DTOs;

public class RoleDto
{
    public int RoleId { get; set; }
    public string? RoleName { get; set; }
    public bool? IsActive { get; set; }
}

public class CreateRoleDto
{
    public string RoleName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

public class UpdateRoleDto
{
    public string RoleName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
