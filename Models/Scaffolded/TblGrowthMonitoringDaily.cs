using System;
using System.Collections.Generic;

namespace ChildCreches.Models.Scaffolded;

public partial class TblGrowthMonitoringDaily
{
    public int MonitoringId { get; set; }

    public string? ChildId { get; set; }

    public DateOnly? Date { get; set; }

    public double? Weight { get; set; }

    public double? Height { get; set; }

    public int? WeightForAgeCat { get; set; }

    public double? WeightForAgeZscore { get; set; }

    public int? WeightForHeightCat { get; set; }

    public double? WeightForHeightZscore { get; set; }

    public int? HeightForAgeCat { get; set; }

    public double? HeightForAgeZscore { get; set; }

    public DateOnly? CreatedDate { get; set; }

    public int? CreatedBy { get; set; }

    public DateOnly? LastUpdatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public string? CentreStatus { get; set; }

    public virtual ChildRegistrationAdmission? Child { get; set; }
}
