using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

[Table("tblImmunizationList")]
public partial class tblImmunizationList
{
    [Key]
    public int vaccinationId { get; set; }

    [StringLength(100)]
    public string? vaccinationName { get; set; }

    public DateOnly? dueAge { get; set; }

    public DateOnly? siteOfVaccination { get; set; }

    [StringLength(100)]
    public string? catageory { get; set; }

    [InverseProperty("vaccination")]
    public virtual ICollection<tblChildImmunization> tblChildImmunizations { get; set; } = new List<tblChildImmunization>();
}
