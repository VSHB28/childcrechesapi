using System.ComponentModel.DataAnnotations;

namespace ChildCreches.DTOs;

public class TblUsersGeographyDto
{
    public int MappingId { get; set; }
    public int? UserId { get; set; }
    public int? StateId { get; set; }
    public int? DistrictId { get; set; }
    public int? BlockId { get; set; }
    public int GpId { get; set; }
    public int VillageId { get; set; }
    public int CenterId { get; set; }
    public bool? IsActive { get; set; }
    public DateOnly? CreatedAt { get; set; }
    public int? CreatedBy { get; set; }
    public DateOnly? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }

    // Navigation properties for display
    public string? UserName { get; set; }
    public string? StateName { get; set; }
    public string? DistrictName { get; set; }
    public string? BlockName { get; set; }
    public string? GpName { get; set; }
    public string? VillageName { get; set; }
    public string? CenterName { get; set; }
    public string? CenterCode { get; set; }
}

public class CreateTblUsersGeographyDto
{
    [Required(ErrorMessage = "UserId is required")]
    public int UserId { get; set; }

    public int? StateId { get; set; }
    public int? DistrictId { get; set; }
    public int? BlockId { get; set; }

    [Required(ErrorMessage = "GpId is required")]
    public int GpId { get; set; }

    [Required(ErrorMessage = "VillageId is required")]
    public int VillageId { get; set; }

    [Required(ErrorMessage = "CenterId is required")]
    public int CenterId { get; set; }

    public bool? IsActive { get; set; } = true;
    public int? CreatedBy { get; set; }
}

public class UpdateTblUsersGeographyDto
{
    public int? UserId { get; set; }
    public int? StateId { get; set; }
    public int? DistrictId { get; set; }
    public int? BlockId { get; set; }
    public int? GpId { get; set; }
    public int? VillageId { get; set; }
    public int? CenterId { get; set; }
    public bool? IsActive { get; set; }
    public int? UpdatedBy { get; set; }
}

public class TblUsersGeographyListDto
{
    public int MappingId { get; set; }
    public int? UserId { get; set; }
    public string? UserName { get; set; }
    public string? StateName { get; set; }
    public string? DistrictName { get; set; }
    public string? BlockName { get; set; }
    public string? GpName { get; set; }
    public string? VillageName { get; set; }
    public string? CenterName { get; set; }
    public string? CenterCode { get; set; }
    public bool? IsActive { get; set; }
    public DateOnly? CreatedAt { get; set; }
}