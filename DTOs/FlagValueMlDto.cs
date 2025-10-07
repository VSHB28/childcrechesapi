using System.ComponentModel.DataAnnotations;

namespace ChildCreches.DTOs;

public class FlagValueMlDto
{
    public int Id { get; set; }
    public int FlagValueId { get; set; }
    public int LanguageCode { get; set; }
    public string TranslatedValue { get; set; } = string.Empty;
    public string? FlagValueOriginal { get; set; }
    public int? FlagCode { get; set; }
    public int? ValueId { get; set; }
}

public class CreateFlagValueMlDto
{
    [Required]
    public int FlagValueId { get; set; }
    
    [Required]
    public int LanguageCode { get; set; }
    
    [Required]
    [MaxLength(500)]
    public string TranslatedValue { get; set; } = string.Empty;
}

public class UpdateFlagValueMlDto
{
    public int? Id { get; set; } // Null for new translations
    [Required]
    public int LanguageCode { get; set; }
    [Required]
    [MaxLength(500)]
    public string TranslatedValue { get; set; } = string.Empty;
}

public class FlagValueMlGroupDto
{
    public int FlagValueId { get; set; }
    public string OriginalValue { get; set; } = string.Empty;
    public int? FlagCode { get; set; }
    public int ValueId { get; set; }
    public List<FlagValueMlDto> Translations { get; set; } = new();
}

public class LanguageSpecificFlagDto
{
    public int LanguageCode { get; set; }
    public List<FlagValueMlDto> FlagTranslations { get; set; } = new();
}

public class BulkTranslationDto
{
    [Required]
    public int LanguageCode { get; set; }
    
    [Required]
    public List<BulkTranslationItemDto> Translations { get; set; } = new();
}

public class BulkTranslationItemDto
{
    [Required]
    public int FlagValueId { get; set; }
    
    [Required]
    [MaxLength(500)]
    public string TranslatedValue { get; set; } = string.Empty;
}

public class BulkUpdateFlagValueMlDto
{
    [Required]
    public int LanguageCode { get; set; }
    
    [Required]
    public List<UpdateBulkTranslationItemDto> Translations { get; set; } = new();
}

public class UpdateBulkTranslationItemDto
{
    [Required]
    public int Id { get; set; }
    
    [Required]
    [MaxLength(500)]
    public string TranslatedValue { get; set; } = string.Empty;
}
