using System;
using System.Collections.Generic;

namespace ChildCreches.Models;

public partial class FlagValue
{
    public int Id { get; set; }

    public int ValueId { get; set; }

    public string Value { get; set; } = null!;

    public int FlagCode { get; set; }

    public int? Sequence { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? CreatedBy { get; set; }

    public string? UpdatedBy { get; set; }

    public virtual Mstflag FlagCodeNavigation { get; set; } = null!;

    public virtual ICollection<FlagValueMl> FlagValueMls { get; set; } = new List<FlagValueMl>();
}
