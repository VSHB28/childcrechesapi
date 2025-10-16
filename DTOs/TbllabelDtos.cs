using System.ComponentModel.DataAnnotations;
using ChildCreches.Models;

namespace ChildCreches.DTOs;

public record TbllabelDto
(
    int Id,
    int LabelMasterId,
    string LblKey,
    string LabelValue,
    bool IsActive,
    int Languageid,
    string? Icon
);

public record CreateTbllabelDto
{
    [Required]
    public int LabelMasterId { get; init; }

    [Required]
    public string LblKey { get; init; } = string.Empty;

    [Required]
    public string LabelValue { get; init; } = string.Empty;

    public bool IsActive { get; init; } = true;

    public int Languageid { get; init; } = 1;

    public string? Icon { get; init; }
}

public record UpdateTbllabelDto
{
    [Required]
    public string LblKey { get; init; } = string.Empty;

    [Required]
    public string LabelValue { get; init; } = string.Empty;

    public bool IsActive { get; init; } = true;

    public int Languageid { get; init; } = 1;

    public string? Icon { get; init; }
}

public record TbllabelMasterDto
(
    int LabelMasterId,
    string LblKey,
    string LblText,
    string? Icon,
    int? ScreenId,
    bool IsActive,
    IEnumerable<TbllabelDto> Tbllabels
);

public record CreateTbllabelMasterDto
{
    [Required]
    public string LblKey { get; init; } = string.Empty;

    [Required]
    public string LblText { get; init; } = string.Empty;

    public string? Icon { get; init; }

    public int? ScreenId { get; init; }

    public bool IsActive { get; init; } = true;
}

public record UpdateTbllabelMasterDto
{
    [Required]
    public string LblKey { get; init; } = string.Empty;

    [Required]
    public string LblText { get; init; } = string.Empty;

    public string? Icon { get; init; }

    public int? ScreenId { get; init; }

    public bool IsActive { get; init; } = true;
}


