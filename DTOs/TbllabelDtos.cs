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
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    string? CreatedBy,
    string? UpdatedBy,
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

    public string? CreatedBy { get; init; }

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

    public string? UpdatedBy { get; init; }

    public int Languageid { get; init; } = 1;

    public string? Icon { get; init; }
}

public record TbllabelMasterDto
(
    int Id,
    int? ScreenId,
    string LblKey,
    string LblText,
    string? Icon,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    string? CreatedBy,
    string? UpdatedBy,
    IEnumerable<TbllabelDto> Tbllabels
);

public record CreateTbllabelMasterDto
{
    public int? ScreenId { get; init; }

    [Required]
    public string LblKey { get; init; } = string.Empty;

    [Required]
    public string LblText { get; init; } = string.Empty;

    public string? Icon { get; init; }

    public bool IsActive { get; init; } = true;

    public string? CreatedBy { get; init; }
}

public record UpdateTbllabelMasterDto
{
    public int? ScreenId { get; init; }

    [Required]
    public string LblKey { get; init; } = string.Empty;

    [Required]
    public string LblText { get; init; } = string.Empty;

    public string? Icon { get; init; }

    public bool IsActive { get; init; } = true;

    public string? UpdatedBy { get; init; }
}


