using System;
using System.Collections.Generic;

namespace ChildCreches.Models;

public partial class TblPatnerOrganitation
{
    public int PatnerId { get; set; }

    public string? PatnerCode { get; set; }

    public string? PatnerName { get; set; }

    public int? PatnerType { get; set; }

    public string? Email { get; set; }

    public string? MobileNumber { get; set; }

    public string? IsActive { get; set; }

    public DateOnly? CreatedDate { get; set; }

    public int? CreatedBy { get; set; }

    public DateOnly? LastUpdatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public string? CentreStatus { get; set; }

    public virtual ICollection<CenterStructure> CenterStructures { get; set; } = new List<CenterStructure>();

    public virtual ICollection<TblUser> TblUsers { get; set; } = new List<TblUser>();
}
