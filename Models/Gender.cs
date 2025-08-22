using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildApp_BRD.Models;

[Table("genders")]
[Index("GenderName", Name = "genders_gender_name_key", IsUnique = true)]
public partial class Gender
{
    [Key]
    [Column("gender_id")]
    public int GenderId { get; set; }

    [Column("gender_name")]
    [StringLength(50)]
    public string GenderName { get; set; } = null!;
}
