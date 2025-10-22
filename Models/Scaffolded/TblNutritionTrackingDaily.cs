using System;
using System.Collections.Generic;

namespace ChildCreches.Models.Scaffolded;

public partial class TblNutritionTrackingDaily
{
    public int MonitoringId { get; set; }

    public string? ChildId { get; set; }

    public DateOnly? Date { get; set; }

    public int? MorningDietId { get; set; }

    public int? MorningExtraDietId { get; set; }

    public int? AfternoonDietId { get; set; }

    public int? AfternoonExtraDietId { get; set; }

    public int? EveningDietId { get; set; }

    public int? EveningExtraDietId { get; set; }

    public DateOnly? CreatedDate { get; set; }

    public int? CreatedBy { get; set; }

    public DateOnly? LastUpdatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public string? CentreStatus { get; set; }

    public virtual ChildRegistrationAdmission? Child { get; set; }
}
