using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ChildApp_BRD.DTOs
{
    /// <summary>
    /// Main DTO for LocationState
    /// </summary>
    public class LocationStateDto
    {
        public int StateId { get; set; }
        public string StateName { get; set; } = string.Empty;
        public string? StateCode { get; set; }
        public bool IsActive { get; set; }
        public string CreatedAt { get; set; } = string.Empty;
        public string UpdatedAt { get; set; } = string.Empty;
    }
    /// <summary>
    /// Create DTO for LocationState
    /// </summary>
    public class CreateLocationStateDto
    {
        public int StateId { get; set; }
        public string StateName { get; set; } = string.Empty;
        public string? StateCode { get; set; }
        [Required]
        public bool IsActive { get; set; }
        [Required]
        public string CreatedAt { get; set; } = string.Empty;
        public string UpdatedAt { get; set; } = string.Empty;
    }
    /// <summary>
    /// Update DTO for LocationState
    /// </summary>
    public class UpdateLocationStateDto
    {
        public int StateId { get; set; }
        public string StateName { get; set; } = string.Empty;
        public string? StateCode { get; set; }
        [Required]
        public bool IsActive { get; set; }
        [Required]
        public string CreatedAt { get; set; } = string.Empty;
        public string UpdatedAt { get; set; } = string.Empty;
    }
}
