namespace ChildApp_BRD.DTOs;

/// <summary>
/// DTO for Location State
/// </summary>
public class LocationStateDto
{
    public int StateId { get; set; }
    public string? StateName { get; set; }
    public string? StateCode { get; set; }
    public bool? IsActive { get; set; }
}

/// <summary>
/// DTO for Location District
/// </summary>
public class LocationDistrictDto
{
    public int DistrictId { get; set; }
    public string? DistrictName { get; set; }
    public string? DistrictCode { get; set; }
    public int? StateId { get; set; }
    public string? StateName { get; set; }
    public bool? IsActive { get; set; }
}

/// <summary>
/// DTO for Location Block
/// </summary>
public class LocationBlockDto
{
    public int BlockId { get; set; }
    public string? BlockName { get; set; }
    public string? BlockCode { get; set; }
    public int? DistrictId { get; set; }
    public string? DistrictName { get; set; }
    public bool? IsActive { get; set; }
}

/// <summary>
/// DTO for Location GP (Gram Panchayat)
/// </summary>
public class LocationGpDto
{
    public int GpId { get; set; }
    public string? GpName { get; set; }
    public string? GpCode { get; set; }
    public int? BlockId { get; set; }
    public string? BlockName { get; set; }
    public bool? IsActive { get; set; }
}
