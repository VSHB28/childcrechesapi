namespace ChildCreches.DTOs;

/// <summary>
/// Pagination request DTO
/// </summary>
public class PaginationDto
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

/// <summary>
/// Paginated response DTO
/// </summary>
public class PaginatedResponseDto<T>
{
    public IEnumerable<T> Data { get; set; } = new List<T>();
    public int TotalRecords { get; set; }
    public int TotalPages { get; set; }
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public bool HasNextPage { get; set; }
    public bool HasPreviousPage { get; set; }
}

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
/// DTO for location state translation
/// </summary>
public class LocationStateTranslationDto
{
    public int LanguageCode { get; set; }
    public string StateName { get; set; } = string.Empty;
}

/// <summary>
/// DTO for creating new state
/// </summary>
public class CreateLocationStateDto
{
    public string StateName { get; set; } = string.Empty;
    public string StateCode { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public List<LocationStateTranslationDto> Translations { get; set; } = new List<LocationStateTranslationDto>();
}

/// <summary>
/// DTO for updating state
/// </summary>
public class UpdateLocationStateDto
{
    public string? StateName { get; set; }
    public string? StateCode { get; set; }
    public bool? IsActive { get; set; }

    /// <summary>
    /// List of translations for different languages
    /// </summary>
    public List<LocationStateTranslationDto>? Translations { get; set; }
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
/// DTO for location district translation
/// </summary>
public class LocationDistrictTranslationDto
{
    public int LanguageCode { get; set; }
    public string DistrictName { get; set; } = string.Empty;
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
    public List<LocationDistrictTranslationDto> Translations { get; set; } = new List<LocationDistrictTranslationDto>();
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

    /// <summary>
    /// List of translations for different languages
    /// </summary>
    public List<LocationDistrictTranslationDto>? Translations { get; set; }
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
    public int? StateId { get; set; }
    public string? StateName { get; set; }
    public bool? IsActive { get; set; }
}

/// <summary>
/// DTO for location block translation
/// </summary>
public class LocationBlockTranslationDto
{
    public int LanguageCode { get; set; }
    public string BlockName { get; set; } = string.Empty;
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
    public List<LocationBlockTranslationDto> Translations { get; set; } = new List<LocationBlockTranslationDto>();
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

    /// <summary>
    /// List of translations for different languages
    /// </summary>
    public List<LocationBlockTranslationDto>? Translations { get; set; }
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
    public int? DistrictId { get; set; }
    public string? DistrictName { get; set; }
    public int? StateId { get; set; }
    public string? StateName { get; set; }
    public bool? IsActive { get; set; }
}

/// <summary>
/// DTO for location GP translation
/// </summary>
public class LocationGpTranslationDto
{
    public int LanguageCode { get; set; }
    public string GpName { get; set; } = string.Empty;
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
    public List<LocationGpTranslationDto> Translations { get; set; } = new List<LocationGpTranslationDto>();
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

    /// <summary>
    /// List of translations for different languages
    /// </summary>
    public List<LocationGpTranslationDto>? Translations { get; set; }
}

/// <summary>
/// DTO for Location Village
/// </summary>
public class LocationVillageDto
{
    public int VillageId { get; set; }
    public string? VillageName { get; set; }
    public string? VillageCode { get; set; }
    public int? GpId { get; set; }
    public string? GpName { get; set; }
    public int? BlockId { get; set; }
    public string? BlockName { get; set; }
    public int? DistrictId { get; set; }
    public string? DistrictName { get; set; }
    public int? StateId { get; set; }
    public string? StateName { get; set; }
    public string? PinCode { get; set; }
    public bool? IsActive { get; set; }
    public int? RegionId { get; set; }
}

/// <summary>
/// DTO for location village translation
/// </summary>
public class LocationVillageTranslationDto
{
    public int LanguageCode { get; set; }
    public string VillageName { get; set; } = string.Empty;
}

/// <summary>
/// DTO for creating new village
/// </summary>
public class CreateLocationVillageDto
{
    public string VillageName { get; set; } = string.Empty;
    public string VillageCode { get; set; } = string.Empty;
    public int GpId { get; set; }
    public string? PinCode { get; set; }
    public bool IsActive { get; set; } = true;
    public int? RegionId { get; set; }
    public List<LocationVillageTranslationDto> Translations { get; set; } = new List<LocationVillageTranslationDto>();
}

/// <summary>
/// DTO for updating village
/// </summary>
public class UpdateLocationVillageDto
{
    public string? VillageName { get; set; }
    public string? VillageCode { get; set; }
    public int? GpId { get; set; }
    public string? PinCode { get; set; }
    public bool? IsActive { get; set; }
    public int? RegionId { get; set; }

    /// <summary>
    /// List of translations for different languages
    /// </summary>
    public List<LocationVillageTranslationDto>? Translations { get; set; }
}


/// <summary>
/// DTO for location state translation
/// </summary>
public class LocationStateMLDto
{
    public string? StateName { get; set; } = string.Empty;
    public int? LanguageCode { get; set; }
    public int? StateId { get; set; }
}
public class updateLocationStateMLDto
{
    public string? StateName { get; set; } = string.Empty;
}
public class deleteLocationStateMLDto
{
    public bool? IsActive { get; set; }
}

/// <summary>
/// DTO for location state translation
/// </summary>
public class LocationDistrictMLDto
{
    public int DistrictID { get; set; }
    public int LanguageCode { get; set; }
    public string DistrictName { get; set; } = string.Empty;
    public int StateId { get; set; }
}
public class updateLocationDistrictMLDto
{
    public string DistrictName { get; set; } = string.Empty;
}
public class deleteLocationDistrictMLDto
{
    public bool? IsActive { get; set; }
}

/// <summary>
/// DTO for location block translation
/// </summary>
public class LocationBlockMLDto
{
    public string BlockName { get; set; } = string.Empty;
    public int LanguageCode { get; set; }
    public int BlockId { get; set; }
    public int DistrictId { get; set; }
    public int StateId { get; set; }
}
public class updateLocationBlockMLDto
{
    public string? BlockName { get; set; }
}
public class deleteLocationBlockMLDto
{
    public bool? IsActive { get; set; }
}
/// <summary>
/// DTO for location GP translation
/// </summary>
public class LocationGpMLDto
{
    public int GpID { get; set; }
    public int LanguageCode { get; set; }
    public string GpName { get; set; } = string.Empty;
    public int StateId { get; set; }
    public int DistrictID { get; set; }
    public int BlockID { get; set; }
}
public class updateLocationGpMLDto
{
    public string? GpName { get; set; }
}
public class deleteLocationGpMLDto
{
    public bool? IsActive { get; set; }
}
/// <summary>
/// DTO for location village translation
/// </summary>
public class LocationVillageMLDto
{
    public int VillageID { get; set; }
    public int LanguageCode { get; set; }
    public string VillageName { get; set; } = string.Empty;
    public int StateID { get; set; }
    public int DistrictID { get; set; }
    public int BlockID { get; set; }
    public int GpID { get; set; }
}
public class updateLocationVillageMLDto
{
    public string? VillageName { get; set; }
}
public class deleteLocationVillageMLDto
{
    public bool? IsActive { get; set; }
}