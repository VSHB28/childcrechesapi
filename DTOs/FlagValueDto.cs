namespace ChildCreches.DTOs;

public class FlagValueDto
{
    public int Id { get; set; }
    public int ValueId { get; set; }
    public string Value { get; set; } = null!;
    public int FlagId { get; set; }
    public string? FlagName { get; set; }
    public bool? IsDeleted { get; set; }
    public int? Sequence { get; set; }
    public string? Icon { get; set; }
    public int? Languageid { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
}

public class CreateFlagValueDto
{
    public int ValueId { get; set; }
    public string Value { get; set; } = null!;
    public int FlagId { get; set; }
    public int? Sequence { get; set; }
    public string? Icon { get; set; }
    public int? Languageid { get; set; }
}

public class UpdateFlagValueDto
{
    public string? Value { get; set; }
    public int? Sequence { get; set; }
    public bool? IsDeleted { get; set; }
    public string? Icon { get; set; }
    public int? Languageid { get; set; }
}

public class FlagValueListDto
{
    public int FlagId { get; set; }
    public string FlagName { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public List<FlagValueDto> Values { get; set; } = new List<FlagValueDto>();
}

// Combined DTO for the new combined API
public class CombinedFlagDto
{
    public int FlagId { get; set; }
    public string FlagName { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
    public List<FlagValueDto> FlagValues { get; set; } = new List<FlagValueDto>();
}

public class CreateCombinedFlagDto
{
    public string FlagName { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public List<CreateFlagValueDto> FlagValues { get; set; } = new List<CreateFlagValueDto>();
}

public class UpdateCombinedFlagDto
{
    public string? FlagName { get; set; }
    public string? Description { get; set; }
    public bool? IsActive { get; set; }
    public List<UpdateFlagValueDto>? FlagValues { get; set; }
}
