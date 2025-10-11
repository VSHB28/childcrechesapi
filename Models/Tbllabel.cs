using System;
using System.Collections.Generic;

namespace ChildCreches.Models;

public partial class Tbllabel
{
    public int Id { get; set; }

    public int LabelMasterId { get; set; }

    public string LblKey { get; set; } = null!;

    public string LabelValue { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? CreatedBy { get; set; }

    public string? UpdatedBy { get; set; }

    public int Languageid { get; set; } = 1; // Default language ID

    public string? Icon { get; set; }

    public virtual TbllabelMaster LabelMaster { get; set; } = null!;
}
