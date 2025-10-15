using System;
using System.Collections.Generic;

namespace ChildCreches.Models;

public partial class LocationDistrict
{
    public int DistrictId { get; set; }

    public int? StateId { get; set; }

    public string? DistrictName { get; set; }

    public string? DistrictCode { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<LocationBlock> LocationBlocks { get; set; } = new List<LocationBlock>();

    public virtual ICollection<LocationBlocksMl> LocationBlocksMls { get; set; } = new List<LocationBlocksMl>();

    public virtual ICollection<LocationDistrictsMl> LocationDistrictsMls { get; set; } = new List<LocationDistrictsMl>();

    public virtual LocationState? State { get; set; }

    public virtual ICollection<TblHouseholdRegistration> TblHouseholdRegistrations { get; set; } = new List<TblHouseholdRegistration>();
}
