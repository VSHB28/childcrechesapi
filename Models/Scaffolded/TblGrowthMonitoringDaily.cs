using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

[Table("tblGrowthMonitoringDaily")]
[Index("childId", Name = "IX_tblGrowthMonitoringDaily_childId")]
public partial class tblGrowthMonitoringDaily
{
    [Key]
    public int monitoringId { get; set; }

    [StringLength(50)]
    public string? childId { get; set; }

    public DateOnly? date { get; set; }

    public double? weight { get; set; }

    public double? height { get; set; }

    public int? weightForAgeCat { get; set; }

    public double? weightForAgeZscore { get; set; }

    public int? weightForHeightCat { get; set; }

    public double? weightForHeightZscore { get; set; }

    public int? heightForAgeCat { get; set; }

    public double? heightForAgeZscore { get; set; }

    public DateOnly? createdDate { get; set; }

    public int? createdBy { get; set; }

    public DateOnly? lastUpdatedDate { get; set; }

    public int? updatedBy { get; set; }

    [StringLength(20)]
    public string? centreStatus { get; set; }

    [ForeignKey("childId")]
    [InverseProperty("tblGrowthMonitoringDailies")]
    public virtual childRegistrationAdmission? child { get; set; }
}
