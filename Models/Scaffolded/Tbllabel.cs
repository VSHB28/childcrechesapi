using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

[Table("tbllabel")]
public partial class tbllabel
{
    [Key]
    public int id { get; set; }

    public int labelmasterid { get; set; }

    public string lblkey { get; set; } = null!;

    public string labelvalue { get; set; } = null!;

    public bool isactive { get; set; }

    public int languageid { get; set; }

    public string? icon { get; set; }
}
