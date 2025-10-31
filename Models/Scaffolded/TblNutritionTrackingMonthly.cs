using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

[Table("tblNutritionTrackingMonthly")]
[Index("childId", Name = "IX_tblNutritionTrackingMonthly_childId")]
public partial class tblNutritionTrackingMonthly
{
    [Key]
    public int id { get; set; }

    public int? yearId { get; set; }

    public int? monthId { get; set; }

    [StringLength(50)]
    public string? childId { get; set; }

    [StringLength(255)]
    public string? nutritionS { get; set; }

    [StringLength(1000)]
    public string? nutritionJSON { get; set; }

    [StringLength(255)]
    public string? extraNutritionS { get; set; }

    [StringLength(1000)]
    public string? extraNutritionJSON { get; set; }

    public DateOnly? createdDate { get; set; }

    public int? createdBy { get; set; }

    public DateOnly? lastUpdatedDate { get; set; }

    public int? updatedBy { get; set; }

    [StringLength(20)]
    public string? centreStatus { get; set; }

    [ForeignKey("childId")]
    [InverseProperty("tblNutritionTrackingMonthlies")]
    public virtual childRegistrationAdmission? child { get; set; }
}
