using System;
using System.Collections.Generic;

namespace ChildCreches.Models;

public partial class Mstflag
{
    public int Id { get; set; }

    public string FlagName { get; set; } = null!;

    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? CreatedBy { get; set; }

    public string? UpdatedBy { get; set; }

    public virtual ICollection<FlagValue> FlagValues { get; set; } = new List<FlagValue>();
}
