using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ChildApp_BRD.DTOs
{
    /// <summary>
    /// Main DTO for RoleMenu
    /// </summary>
    public class RoleMenuDto
    {
        public int RoleMenuId { get; set; }
        public int RoleId { get; set; }
        public int MenuId { get; set; }
        public bool CanView { get; set; }
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public string AssignedAt { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string MenuName { get; set; } = string.Empty;
    }
    /// <summary>
    /// Create DTO for RoleMenu
    /// </summary>
    public class CreateRoleMenuDto
    {
        public int RoleId { get; set; }
        public int MenuId { get; set; }
        [Required]
        public bool CanView { get; set; }
        [Required]
        public bool CanCreate { get; set; }
        [Required]
        public bool CanEdit { get; set; }
        [Required]
        public bool CanDelete { get; set; }
        [Required]
        public string AssignedAt { get; set; } = string.Empty;
        [Required]
        public bool IsActive { get; set; }
    }
    /// <summary>
    /// Update DTO for RoleMenu
    /// </summary>
    public class UpdateRoleMenuDto
    {
        public int RoleMenuId { get; set; }
        public int RoleId { get; set; }
        public int MenuId { get; set; }
        [Required]
        public bool CanView { get; set; }
        [Required]
        public bool CanCreate { get; set; }
        [Required]
        public bool CanEdit { get; set; }
        [Required]
        public bool CanDelete { get; set; }
        [Required]
        public string AssignedAt { get; set; } = string.Empty;
        [Required]
        public bool IsActive { get; set; }
    }
}
