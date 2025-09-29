namespace ChildApp_BRD.DTOs;

public class FlagValueDto
{
    public int Id { get; set; }
    public int ValueId { get; set; }
    public string Value { get; set; } = null!;
    public int FlagCode { get; set; }
    public string? FlagName { get; set; }
    public bool? IsDeleted { get; set; }
    public int? Sequence { get; set; }
    public List<FlagValueTranslationDto> Translations { get; set; } = new List<FlagValueTranslationDto>();
}

public class FlagValueTranslationDto
{
    public int Id { get; set; }
    public int FlagValueId { get; set; }
    public int LanguageCode { get; set; }
    public string TranslatedValue { get; set; } = null!;
}

public class CreateFlagValueDto
{
    public int ValueId { get; set; }
    public string Value { get; set; } = null!;
    public int FlagCode { get; set; }
    public int? Sequence { get; set; }
    public List<CreateFlagValueTranslationDto> Translations { get; set; } = new List<CreateFlagValueTranslationDto>();
}

public class CreateFlagValueTranslationDto
{
    public int LanguageCode { get; set; }
    public string TranslatedValue { get; set; } = null!;
}

public class UpdateFlagValueDto
{
    public string? Value { get; set; }
    public int? Sequence { get; set; }
    public bool? IsDeleted { get; set; }
    public List<UpdateFlagValueTranslationDto>? Translations { get; set; }
}

public class UpdateFlagValueTranslationDto
{
    public int? Id { get; set; } // Null for new translations
    public int LanguageCode { get; set; }
    public string TranslatedValue { get; set; } = null!;
}

public class FlagValueListDto
{
    public int FlagCode { get; set; }
    public string FlagName { get; set; } = null!;
    public List<FlagValueDto> Values { get; set; } = new List<FlagValueDto>();
}
