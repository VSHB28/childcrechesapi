using System;
using System.Collections.Generic;

namespace ChildCreches.Models;

public partial class TblAdmissionCategory
{
    public int CategoryId { get; set; }

    public string Category { get; set; } = null!;

    public string? Description { get; set; }

    public int? MinAge { get; set; }

    public int? MaxAge { get; set; }

    public bool IsActive { get; set; }

    public string? Icon { get; set; }
}
