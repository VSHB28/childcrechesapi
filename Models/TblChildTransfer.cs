using System;
using System.Collections.Generic;

namespace ChildCreches.Models;

public partial class TblChildTransfer
{
    public int ChildTrackingId { get; set; }

    public string? ChildId { get; set; }

    public string? ChildTrakingId { get; set; }

    public int? CurrentCategory { get; set; }

    public int? NewCategory { get; set; }

    public DateOnly? TransferDate { get; set; }

    public int? CurrentCenterId { get; set; }

    public int? NewCenterId { get; set; }

    public DateOnly? CreatedDate { get; set; }

    public int? CreatedBy { get; set; }

    public DateOnly? LastUpdatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public string? CentreStatus { get; set; }

    public virtual ChildRegistrationAdmission? Child { get; set; }

    public virtual TblChildCategory? CurrentCategoryNavigation { get; set; }

    public virtual CenterStructure? CurrentCenter { get; set; }

    public virtual TblChildCategory? NewCategoryNavigation { get; set; }

    public virtual CenterStructure? NewCenter { get; set; }
}
