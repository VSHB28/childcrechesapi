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
/// DTO for creating new state
/// </summary>
public class CreateLocationStateDto
{
    public string StateName { get; set; } = string.Empty;
    public string StateCode { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// DTO for updating state
/// </summary>
public class UpdateLocationStateDto
{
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
/// DTO for creating new district
/// </summary>
public class CreateLocationDistrictDto
{
    public string DistrictName { get; set; } = string.Empty;
    public string DistrictCode { get; set; } = string.Empty;
    public int StateId { get; set; }
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// DTO for updating district
/// </summary>
public class UpdateLocationDistrictDto
{
    public string? DistrictName { get; set; }
    public string? DistrictCode { get; set; }
    public int? StateId { get; set; }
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
/// DTO for creating new block
/// </summary>
public class CreateLocationBlockDto
{
    public string BlockName { get; set; } = string.Empty;
    public string BlockCode { get; set; } = string.Empty;
    public int DistrictId { get; set; }
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// DTO for updating block
/// </summary>
public class UpdateLocationBlockDto
{
    public string? BlockName { get; set; }
    public string? BlockCode { get; set; }
    public int? DistrictId { get; set; }
    public bool? IsActive { get; set; }
}

/// <summary>
/// DTO for Location GP (Gram Panchayat/Village)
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

/// <summary>
/// DTO for creating new GP
/// </summary>
public class CreateLocationGpDto
{
    public string GpName { get; set; } = string.Empty;
    public string GpCode { get; set; } = string.Empty;
    public int BlockId { get; set; }
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// DTO for updating GP
/// </summary>
public class UpdateLocationGpDto
{
    public string? GpName { get; set; }
    public string? GpCode { get; set; }
    public int? BlockId { get; set; }
    public bool? IsActive { get; set; }
}
