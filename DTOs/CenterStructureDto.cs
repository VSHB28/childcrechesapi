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
    public string? CentreCode { get; set; }
    public string CentreName { get; set; } = null!;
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
    public int? CreatedBy { get; set; }
    public string? CentreStatus { get; set; } = "Active";
}

public class UpdateCenterStructureDto
{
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
    public int? UpdatedBy { get; set; }
    public string? CentreStatus { get; set; }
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
