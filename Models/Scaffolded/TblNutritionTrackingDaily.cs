using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

[Table("tblNutritionTrackingDaily")]
[Index("childId", Name = "IX_tblNutritionTrackingDaily_childId")]
public partial class tblNutritionTrackingDaily
{
    [Key]
    public int monitoringId { get; set; }

    [StringLength(50)]
    public string? childId { get; set; }

    public DateOnly? date { get; set; }

    public int? morningDietId { get; set; }

    public int? morningExtraDietId { get; set; }

    public int? afternoonDietId { get; set; }

    public int? afternoonExtraDietId { get; set; }

    public int? eveningDietId { get; set; }

    public int? eveningExtraDietId { get; set; }

    public DateOnly? createdDate { get; set; }

    public int? createdBy { get; set; }

    public DateOnly? lastUpdatedDate { get; set; }

    public int? updatedBy { get; set; }

    [StringLength(20)]
    public string? centreStatus { get; set; }

    [ForeignKey("childId")]
    [InverseProperty("tblNutritionTrackingDailies")]
    public virtual childRegistrationAdmission? child { get; set; }
}
