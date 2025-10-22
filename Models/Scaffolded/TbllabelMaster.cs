using System;
using System.Collections.Generic;

namespace ChildCreches.Models.Scaffolded;

public partial class TbllabelMaster
{
    public int LabelMasterId { get; set; }

    public string LblKey { get; set; } = null!;

    public string LblText { get; set; } = null!;

    public string? Icon { get; set; }

    public int? ScreenId { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<Tbllabel> Tbllabels { get; set; } = new List<Tbllabel>();
}
