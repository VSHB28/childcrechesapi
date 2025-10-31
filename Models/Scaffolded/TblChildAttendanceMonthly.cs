using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

[Table("tblChildAttendanceMonthly")]
[Index("childId", Name = "IX_tblChildAttendanceMonthly_childId")]
public partial class tblChildAttendanceMonthly
{
    [Key]
    public int id { get; set; }

    public int yearId { get; set; }

    public int monthId { get; set; }

    [StringLength(50)]
    public string? childId { get; set; }

    [StringLength(255)]
    public string? attendanceS { get; set; }

    [StringLength(1000)]
    public string? attendanceJSON { get; set; }

    public DateOnly createdDate { get; set; }

    public int createdBy { get; set; }

    public DateOnly? lastUpdatedDate { get; set; }

    public int? updatedBy { get; set; }

    [StringLength(20)]
    public string centreStatus { get; set; } = null!;

    [ForeignKey("childId")]
    [InverseProperty("tblChildAttendanceMonthlies")]
    public virtual childRegistrationAdmission? child { get; set; }
}
