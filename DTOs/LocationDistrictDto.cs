using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ChildApp_BRD.DTOs
{
    /// <summary>
    /// Main DTO for LocationDistrict
    /// </summary>
    public class LocationDistrictDto
    {
        public int DistrictId { get; set; }
        public int StateId { get; set; }
        public string DistrictName { get; set; } = string.Empty;
        public string? DistrictCode { get; set; }
        public bool IsActive { get; set; }
        public string CreatedAt { get; set; } = string.Empty;
        public string UpdatedAt { get; set; } = string.Empty;
        public string StateName { get; set; } = string.Empty;
    }
    /// <summary>
    /// Create DTO for LocationDistrict
    /// </summary>
    public class CreateLocationDistrictDto
    {
        public int DistrictId { get; set; }
        public int StateId { get; set; }
        public string DistrictName { get; set; } = string.Empty;
        public string? DistrictCode { get; set; }
        [Required]
        public bool IsActive { get; set; }
        [Required]
        public string CreatedAt { get; set; } = string.Empty;
        public string UpdatedAt { get; set; } = string.Empty;
    }
    /// <summary>
    /// Update DTO for LocationDistrict
    /// </summary>
    public class UpdateLocationDistrictDto
    {
        public int DistrictId { get; set; }
        public int StateId { get; set; }
        public string DistrictName { get; set; } = string.Empty;
        public string? DistrictCode { get; set; }
        [Required]
        public bool IsActive { get; set; }
        [Required]
        public string CreatedAt { get; set; } = string.Empty;
        public string UpdatedAt { get; set; } = string.Empty;
    }
}
