using System;
using System.Collections.Generic;

namespace ChildCreches.Models.Scaffolded;

public partial class Tbllabel
{
    public int Id { get; set; }

    public int LabelMasterId { get; set; }

    public string LblKey { get; set; } = null!;

    public string LabelValue { get; set; } = null!;

    public bool IsActive { get; set; }

    public int LanguageId { get; set; }

    public string? Icon { get; set; }

    public virtual TbllabelMaster LabelMaster { get; set; } = null!;
}
