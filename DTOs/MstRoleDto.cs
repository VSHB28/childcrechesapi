namespace ChildApp_BRD.DTOs;

/// <summary>
/// DTO for Master Role
/// </summary>
public class MstRoleDto
{
    public int RoleId { get; set; }
    public string? RoleName { get; set; }
    public string? RoleDescription { get; set; }
    public bool? IsActive { get; set; }
    public DateTime? CreatedAt { get; set; }
    public int? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}

/// <summary>
/// DTO for creating new role
/// </summary>
public class CreateMstRoleDto
{
    public string RoleName { get; set; } = string.Empty;
    public string? RoleDescription { get; set; }
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// DTO for updating role
/// </summary>
public class UpdateMstRoleDto
{
    public string? RoleName { get; set; }
    public string? RoleDescription { get; set; }
    public bool? IsActive { get; set; }
}
