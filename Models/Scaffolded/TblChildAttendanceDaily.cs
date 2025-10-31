using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

[Table("tblChildAttendanceDaily")]
[Index("centreId", Name = "IX_tblChildAttendanceDaily_centreId")]
[Index("childId", Name = "IX_tblChildAttendanceDaily_childId")]
public partial class tblChildAttendanceDaily
{
    [Key]
    public int id { get; set; }

    public DateOnly attendanceDate { get; set; }

    public int? centreId { get; set; }

    [StringLength(100)]
    public string? centreName { get; set; }

    [StringLength(50)]
    public string childId { get; set; } = null!;

    public bool? morningAttendance { get; set; }

    public bool? afternoonAttendance { get; set; }

    [StringLength(50)]
    public string attendanceStatus { get; set; } = null!;

    [StringLength(255)]
    public string? reasonForAbsence { get; set; }

    [StringLength(255)]
    public string? subReasonForAbsence { get; set; }

    [StringLength(255)]
    public string? absenceRemarks { get; set; }

    [StringLength(100)]
    public string markedBy { get; set; } = null!;

    [StringLength(100)]
    public string verifiedBy { get; set; } = null!;

    public DateOnly createdDate { get; set; }

    public int createdBy { get; set; }

    public DateOnly? lastUpdatedDate { get; set; }

    public int? updatedBy { get; set; }

    [StringLength(20)]
    public string centreStatus { get; set; } = null!;

    [ForeignKey("childId")]
    [InverseProperty("tblChildAttendanceDailies")]
    public virtual childRegistrationAdmission child { get; set; } = null!;
}
