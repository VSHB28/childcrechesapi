using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

[Table("tblChildImmunization")]
[Index("childId", Name = "IX_tblChildImmunization_childId")]
[Index("vaccinationId", Name = "IX_tblChildImmunization_vaccinationId")]
public partial class tblChildImmunization
{
    [Key]
    public int id { get; set; }

    [StringLength(50)]
    public string? childId { get; set; }

    public int? vaccinationId { get; set; }

    public bool? vaccinationGiven { get; set; }

    public int? source { get; set; }

    public DateOnly? vaccinationDate { get; set; }

    public int? catageory { get; set; }

    public DateOnly? createdDate { get; set; }

    public int? createdBy { get; set; }

    public DateOnly? lastUpdatedDate { get; set; }

    public int? updatedBy { get; set; }

    [StringLength(20)]
    public string? centreStatus { get; set; }

    [ForeignKey("childId")]
    [InverseProperty("tblChildImmunizations")]
    public virtual childRegistrationAdmission? child { get; set; }

    [ForeignKey("vaccinationId")]
    [InverseProperty("tblChildImmunizations")]
    public virtual tblImmunizationList? vaccination { get; set; }
}
