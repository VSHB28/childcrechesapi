namespace ChildApp_BRD.DTOs;

/// <summary>
/// DTO for User Geography mapping
/// </summary>
public class TblUsersGeographyDto
{
    public int UserGeographyId { get; set; }
    public int UserId { get; set; }
    public string? UserName { get; set; }
    public int? StateId { get; set; }
    public string? StateName { get; set; }
    public int? DistrictId { get; set; }
    public string? DistrictName { get; set; }
    public int? BlockId { get; set; }
    public string? BlockName { get; set; }
    public int? VillageId { get; set; }
    public string? GpName { get; set; }
    public bool? IsActive { get; set; }
    public DateTime? CreatedAt { get; set; }
    public int? CreatedBy { get; set; }
}

/// <summary>
/// DTO for creating user geography mapping
/// </summary>
public class CreateTblUsersGeographyDto
{
    public int UserId { get; set; }
    public int? StateId { get; set; }
    public int? DistrictId { get; set; }
    public int? BlockId { get; set; }
    public int? VillageId { get; set; }
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// DTO for updating user geography mapping
/// </summary>
public class UpdateTblUsersGeographyDto
{
    public int? StateId { get; set; }
    public int? DistrictId { get; set; }
    public int? BlockId { get; set; }
    public int? VillageId { get; set; }
    public bool? IsActive { get; set; }
}
