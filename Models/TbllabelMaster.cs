using System;
using System.Collections.Generic;

namespace ChildCreches.Models;

public partial class TbllabelMaster
{
    public int Id { get; set; }

    public int? ScreenId { get; set; }

    public string LblKey { get; set; } = null!;

    public string LblText { get; set; } = null!;

    public string? Icon { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? CreatedBy { get; set; }

    public string? UpdatedBy { get; set; }

    public virtual ICollection<Tbllabel> Tbllabels { get; set; } = new List<Tbllabel>();
}
