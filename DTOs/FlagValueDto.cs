namespace ChildCreches.DTOs;

public class FlagValueDto
{
    public int Id { get; set; }
    public int ValueId { get; set; }
    public string Value { get; set; } = null!;
    public int FlagCode { get; set; }
    public string? FlagName { get; set; }
    public bool? IsDeleted { get; set; }
    public int? Sequence { get; set; }
    public List<FlagValueMlDto> Translations { get; set; } = new List<FlagValueMlDto>();
}

public class CreateFlagValueDto
{
    public int ValueId { get; set; }
    public string Value { get; set; } = null!;
    public int FlagCode { get; set; }
    public int? Sequence { get; set; }
    public List<CreateFlagValueMlDto> Translations { get; set; } = new List<CreateFlagValueMlDto>();
}

public class UpdateFlagValueDto
{
    public string? Value { get; set; }
    public int? Sequence { get; set; }
    public bool? IsDeleted { get; set; }
    public List<UpdateFlagValueMlDto>? Translations { get; set; }
}

public class FlagValueListDto
{
    public int FlagCode { get; set; }
    public string FlagName { get; set; } = null!;
    public List<FlagValueDto> Values { get; set; } = new List<FlagValueDto>();
}
