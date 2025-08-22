using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ChildApp_BRD.DTOs
{
    /// <summary>
    /// Main DTO for LocationVillage
    /// </summary>
    public class LocationVillageDto
    {
        public int VillageId { get; set; }
        public int BlockId { get; set; }
        public string VillageName { get; set; } = string.Empty;
        public string? VillageCode { get; set; }
        public bool IsActive { get; set; }
        public string CreatedAt { get; set; } = string.Empty;
        public string UpdatedAt { get; set; } = string.Empty;
        public string BlockName { get; set; } = string.Empty;
        public string DistrictName { get; set; } = string.Empty;
        public string StateName { get; set; } = string.Empty;
    }
    /// <summary>
    /// Create DTO for LocationVillage
    /// </summary>
    public class CreateLocationVillageDto
    {
        public int VillageId { get; set; }
        public int BlockId { get; set; }
        public string VillageName { get; set; } = string.Empty;
        public string? VillageCode { get; set; }
        [Required]
        public bool IsActive { get; set; }
        [Required]
        public string CreatedAt { get; set; } = string.Empty;
        public string UpdatedAt { get; set; } = string.Empty;
    }
    /// <summary>
    /// Update DTO for LocationVillage
    /// </summary>
    public class UpdateLocationVillageDto
    {
        public int VillageId { get; set; }
        public int BlockId { get; set; }
        public string VillageName { get; set; } = string.Empty;
        public string? VillageCode { get; set; }
        [Required]
        public bool IsActive { get; set; }
        [Required]
        public string CreatedAt { get; set; } = string.Empty;
        public string UpdatedAt { get; set; } = string.Empty;
    }
}
