using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

[Table("tbllabelMaster")]
[Index("ScreenID", Name = "tbllabelmaster_screenid_unique", IsUnique = true)]
public partial class tbllabelMaster
{
    [Key]
    public int labelMasterId { get; set; }

    public string lblKey { get; set; } = null!;

    public string lblText { get; set; } = null!;

    public string? Icon { get; set; }

    public int? ScreenID { get; set; }

    public bool IsActive { get; set; }
}
