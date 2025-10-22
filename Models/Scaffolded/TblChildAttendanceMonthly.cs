using System;
using System.Collections.Generic;

namespace ChildCreches.Models.Scaffolded;

public partial class TblChildAttendanceMonthly
{
    public int Id { get; set; }

    public int YearId { get; set; }

    public int MonthId { get; set; }

    public string? ChildId { get; set; }

    public string? AttendanceS { get; set; }

    public string? AttendanceJson { get; set; }

    public DateOnly CreatedDate { get; set; }

    public int CreatedBy { get; set; }

    public DateOnly? LastUpdatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public string CentreStatus { get; set; } = null!;

    public virtual ChildRegistrationAdmission? Child { get; set; }
}
