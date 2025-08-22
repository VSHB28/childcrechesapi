using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ChildApp_BRD.DTOs
{
    /// <summary>
    /// Main DTO for LocationBlock
    /// </summary>
    public class LocationBlockDto
    {
        public int BlockId { get; set; }
        public int DistrictId { get; set; }
        public string BlockName { get; set; } = string.Empty;
        public string? BlockCode { get; set; }
        public bool IsActive { get; set; }
        public string CreatedAt { get; set; } = string.Empty;
        public string UpdatedAt { get; set; } = string.Empty;
        public string DistrictName { get; set; } = string.Empty;
        public string StateName { get; set; } = string.Empty;
    }
    /// <summary>
    /// Create DTO for LocationBlock
    /// </summary>
    public class CreateLocationBlockDto
    {
        public int BlockId { get; set; }
        public int DistrictId { get; set; }
        public string BlockName { get; set; } = string.Empty;
        public string? BlockCode { get; set; }
        [Required]
        public bool IsActive { get; set; }
        [Required]
        public string CreatedAt { get; set; } = string.Empty;
        public string UpdatedAt { get; set; } = string.Empty;
    }
    /// <summary>
    /// Update DTO for LocationBlock
    /// </summary>
    public class UpdateLocationBlockDto
    {
        public int BlockId { get; set; }
        public int DistrictId { get; set; }
        public string BlockName { get; set; } = string.Empty;
        public string? BlockCode { get; set; }
        [Required]
        public bool IsActive { get; set; }
        [Required]
        public string CreatedAt { get; set; } = string.Empty;
        public string UpdatedAt { get; set; } = string.Empty;
    }
}
