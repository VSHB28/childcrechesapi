using System;
using System.Collections.Generic;

namespace ChildCreches.Models;

public partial class FlagValueMl
{
    public int Id { get; set; }

    public int FlagValueId { get; set; }

    public int LanguageCode { get; set; }

    public string TranslatedValue { get; set; } = null!;

    public int? Sequence { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? CreatedBy { get; set; }

    public string? UpdatedBy { get; set; }

    public virtual FlagValue FlagValue { get; set; } = null!;
}
