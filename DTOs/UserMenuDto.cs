using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ChildApp_BRD.DTOs
{
    /// <summary>
    /// Main DTO for UserMenu
    /// </summary>
    public class UserMenuDto
    {
        public int UserMenuId { get; set; }
        public int UserId { get; set; }
        public int MenuId { get; set; }
        public bool CanView { get; set; }
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public string AssignedAt { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string Username { get; set; } = string.Empty;
        public string MenuName { get; set; } = string.Empty;
    }
    /// <summary>
    /// Create DTO for UserMenu
    /// </summary>
    public class CreateUserMenuDto
    {
        public int UserId { get; set; }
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
    /// Update DTO for UserMenu
    /// </summary>
    public class UpdateUserMenuDto
    {
        public int UserMenuId { get; set; }
        public int UserId { get; set; }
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
