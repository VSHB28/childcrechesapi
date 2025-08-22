using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ChildApp_BRD.DTOs
{
    /// <summary>
    /// Main DTO for UserRole
    /// </summary>
    public class UserRoleDto
    {
        public int UserRoleId { get; set; }
        public int UserId { get; set; }
        public int RoleId { get; set; }
        public string AssignedAt { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string Username { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
    }
    /// <summary>
    /// Create DTO for UserRole
    /// </summary>
    public class CreateUserRoleDto
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
        [Required]
        public string AssignedAt { get; set; } = string.Empty;
        [Required]
        public bool IsActive { get; set; }
    }
    /// <summary>
    /// Update DTO for UserRole
    /// </summary>
    public class UpdateUserRoleDto
    {
        public int UserRoleId { get; set; }
        public int UserId { get; set; }
        public int RoleId { get; set; }
        [Required]
        public string AssignedAt { get; set; } = string.Empty;
        [Required]
        public bool IsActive { get; set; }
    }
}
