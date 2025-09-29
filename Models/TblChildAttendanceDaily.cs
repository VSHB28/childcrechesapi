using System;
using System.Collections.Generic;

namespace ChildApp_BRD.Models;

public partial class TblChildAttendanceDaily
{
    public int Id { get; set; }

    public DateOnly AttendanceDate { get; set; }

    public int? CentreId { get; set; }

    public string? CentreName { get; set; }

    public string ChildId { get; set; } = null!;

    public bool? MorningAttendance { get; set; }

    public bool? AfternoonAttendance { get; set; }

    public string AttendanceStatus { get; set; } = null!;

    public string? ReasonForAbsence { get; set; }

    public string? SubReasonForAbsence { get; set; }

    public string? AbsenceRemarks { get; set; }

    public string MarkedBy { get; set; } = null!;

    public string VerifiedBy { get; set; } = null!;

    public DateOnly CreatedDate { get; set; }

    public int CreatedBy { get; set; }

    public DateOnly? LastUpdatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public string CentreStatus { get; set; } = null!;

    public virtual CenterStructure? Centre { get; set; }

    public virtual ChildRegistrationAdmission Child { get; set; } = null!;
}
