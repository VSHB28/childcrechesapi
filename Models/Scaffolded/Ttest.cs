using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

[Table("ttest")]
public partial class ttest
{
    [Key]
    public int id { get; set; }

    [StringLength(100)]
    public string? name { get; set; }
}
