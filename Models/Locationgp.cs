using System;
using System.Collections.Generic;

namespace ChildCreches.Models;

public partial class LocationGp
{
    public int GpId { get; set; }

    public int? BlockId { get; set; }

    public string? GpName { get; set; }

    public string? GpCode { get; set; }

    public string? PinCode { get; set; }

    public bool? IsActive { get; set; }

    public int? RegionId { get; set; }

    public int? StateId { get; set; }

    public int? DistrictId { get; set; }

    public virtual LocationBlock? Block { get; set; }

    public virtual ICollection<CenterStructure> CenterStructures { get; set; } = new List<CenterStructure>();

    public virtual ICollection<LocationGpMl> LocationGpMls { get; set; } = new List<LocationGpMl>();

    public virtual ICollection<LocationVillageMl> LocationVillageMls { get; set; } = new List<LocationVillageMl>();

    public virtual ICollection<LocationVillage> LocationVillages { get; set; } = new List<LocationVillage>();

    public virtual ICollection<TblUsersGeography> TblUsersGeographies { get; set; } = new List<TblUsersGeography>();
}
