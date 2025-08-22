using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ChildApp_BRD.DTOs
{
    /// <summary>
    /// Main DTO for Setting
    /// </summary>
    public class SettingDto
    {
        public int SettingId { get; set; }
        public string Key { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Category { get; set; } = string.Empty;
        public bool IsEditable { get; set; }
        public string CreatedAt { get; set; } = string.Empty;
        public string UpdatedAt { get; set; } = string.Empty;
    }
    /// <summary>
    /// Create DTO for Setting
    /// </summary>
    public class CreateSettingDto
    {
        public string Key { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Category { get; set; } = string.Empty;
        [Required]
        public bool IsEditable { get; set; }
        [Required]
        public string CreatedAt { get; set; } = string.Empty;
        public string UpdatedAt { get; set; } = string.Empty;
    }
    /// <summary>
    /// Update DTO for Setting
    /// </summary>
    public class UpdateSettingDto
    {
        public int SettingId { get; set; }
        public string Key { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Category { get; set; } = string.Empty;
        [Required]
        public bool IsEditable { get; set; }
        [Required]
        public string CreatedAt { get; set; } = string.Empty;
        public string UpdatedAt { get; set; } = string.Empty;
    }
}
