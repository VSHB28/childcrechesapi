using System.ComponentModel.DataAnnotations;

namespace ChildApp_BRD.DTOs
{
    /// <summary>
    /// Main DTO for TblComman
    /// </summary>
    public class TblCommanDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? CreatedBy { get; set; }
        public string CreatedOn { get; set; } = string.Empty;
        public string? UpdatedBy { get; set; }
        public string UpdatedOn { get; set; } = string.Empty;
        public int? Flag { get; set; }
        public bool? IsActive { get; set; }
    }

    /// <summary>
    /// Create DTO for TblComman
    /// </summary>
    public class CreateTblCommanDto
    {
        [Required]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        public int? Flag { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedOn { get; set; } = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);
        public DateTime UpdatedOn { get; set; } = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);
    }

    /// <summary>
    /// Update DTO for TblComman
    /// </summary>
    public class UpdateTblCommanDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        public int? Flag { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
