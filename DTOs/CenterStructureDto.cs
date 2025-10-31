using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using ChildCreches.Utils;

namespace ChildCreches.DTOs;

public class CenterStructureDto
{
    public int CentreId { get; set; }
    public string? CentreCode { get; set; }
    public string? CentreName { get; set; }
    public int? PartnerId { get; set; }
    public int? CentreRegionId { get; set; }
    public int? CenterModelTypeId { get; set; }
    public int? StateId { get; set; }
    public int? DistrictId { get; set; }
    public int? BlockId { get; set; }
    public int? GpId { get; set; }
    public int? VillageId { get; set; }
    public int? CenterSetting { get; set; }
    public int? CenterSubSetting { get; set; }
    public int? CenterCapacity { get; set; }
    public DateOnly? CreatedDate { get; set; }
    public int? CreatedBy { get; set; }
    public DateOnly? LastUpdatedDate { get; set; }
    public int? UpdatedBy { get; set; }
    public string? CentreStatus { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }

    // Navigation properties for display
    public string? StateName { get; set; }
    public string? DistrictName { get; set; }
    public string? BlockName { get; set; }
    public string? GpName { get; set; }
    public string? VillageName { get; set; }
    public string? PartnerName { get; set; }
}

public class CreateCenterStructureDto
{
    [StringLength(50, ErrorMessage = "CentreCode cannot exceed 50 characters")]
    public string? CentreCode { get; set; }
    
    [Required(ErrorMessage = "CentreName is required")]
    [StringLength(100, ErrorMessage = "CentreName cannot exceed 100 characters")]
    public string CentreName { get; set; } = null!;
    
    [JsonConverter(typeof(FlexibleIntConverter))]
    public int? PartnerId { get; set; }
    
    [JsonConverter(typeof(FlexibleIntConverter))]
    public int? CentreRegionId { get; set; }
    
    [JsonConverter(typeof(FlexibleIntConverter))]
    public int? CenterModelTypeId { get; set; }
    
    [JsonConverter(typeof(FlexibleIntConverter))]
    public int? StateId { get; set; }
    
    [JsonConverter(typeof(FlexibleIntConverter))]
    public int? DistrictId { get; set; }
    
    [JsonConverter(typeof(FlexibleIntConverter))]
    public int? BlockId { get; set; }
    
    [JsonConverter(typeof(FlexibleIntConverter))]
    public int? GpId { get; set; }
    
    [JsonConverter(typeof(FlexibleIntConverter))]
    public int? VillageId { get; set; }
    
    [JsonConverter(typeof(FlexibleIntConverter))]
    public int? CenterSetting { get; set; }
    
    [JsonConverter(typeof(FlexibleIntConverter))]
    public int? CenterSubSetting { get; set; }
    
    [JsonConverter(typeof(FlexibleIntConverter))]
    public int? CenterCapacity { get; set; }
    
    [JsonConverter(typeof(FlexibleIntConverter))]
    public int? CreatedBy { get; set; }
    
    [StringLength(20, ErrorMessage = "CentreStatus cannot exceed 20 characters")]
    public string? CentreStatus { get; set; } = "Active";
}

public class UpdateCenterStructureDto
{
    [StringLength(50, ErrorMessage = "CentreCode cannot exceed 50 characters")]
    public string? CentreCode { get; set; }
    
    [StringLength(100, ErrorMessage = "CentreName cannot exceed 100 characters")]
    public string? CentreName { get; set; }
    
    public int? PartnerId { get; set; }
    public int? CentreRegionId { get; set; }
    public int? CenterModelTypeId { get; set; }
    public int? StateId { get; set; }
    public int? DistrictId { get; set; }
    public int? BlockId { get; set; }
    public int? GpId { get; set; }
    public int? VillageId { get; set; }
    public int? CenterSetting { get; set; }
    public int? CenterSubSetting { get; set; }
    public int? CenterCapacity { get; set; }
    public int? UpdatedBy { get; set; }
    
    [StringLength(20, ErrorMessage = "CentreStatus cannot exceed 20 characters")]
    public string? CentreStatus { get; set; }
    
    public bool? IsActive { get; set; }
}


public class CenterStructureListDto
{
    public int CentreId { get; set; }
    public string? CentreCode { get; set; }
    public string? CentreName { get; set; }
    public string? StateName { get; set; }
    public string? DistrictName { get; set; }
    public string? BlockName { get; set; }
    public string? VillageName { get; set; }
    public string? CentreStatus { get; set; }
    public int? CenterCapacity { get; set; }
    public DateOnly? CreatedDate { get; set; }
}
