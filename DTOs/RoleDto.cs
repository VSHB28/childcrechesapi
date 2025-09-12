using System.ComponentModel.DataAnnotations;

namespace ChildApp_BRD.DTOs;

public class RoleDto
{
    public int RoleId { get; set; }
    public string? RoleName { get; set; }
    public bool? IsActive { get; set; }
}

public class CreateRoleDto
{
    [Required(ErrorMessage = "Role name is required")]
    [StringLength(100, ErrorMessage = "Role name cannot exceed 100 characters")]
    public string RoleName { get; set; } = string.Empty;
    
    public bool IsActive { get; set; } = true;
}

public class UpdateRoleDto
{
    [Required(ErrorMessage = "Role name is required")]
    [StringLength(100, ErrorMessage = "Role name cannot exceed 100 characters")]
    public string RoleName { get; set; } = string.Empty;
    
    public bool IsActive { get; set; }
}
