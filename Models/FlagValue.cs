using System;
using System.Collections.Generic;

namespace ChildCreches.Models;

public partial class FlagValue
{
    public int ValueId { get; set; }

    public string Value { get; set; } = null!;

    public int FlagId { get; set; }

    public int? Sequence { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    public string? Icon { get; set; }

    public int? LanguageId { get; set; }

    public int Id { get; set; }

    public int Id1 { get; set; }

    public virtual Mstflag Flag { get; set; } = null!;
}
