using System;
using System.Collections.Generic;

namespace ChildCreches.Models;

public partial class LocationBlock
{
    public int BlockId { get; set; }

    public string? BlockName { get; set; }

    public string? BlockCode { get; set; }

    public bool? IsActive { get; set; }

    public int? RegionId { get; set; }

    public int? DistrictId { get; set; }

    public int? StateId { get; set; }

    public virtual ICollection<CenterStructure> CenterStructures { get; set; } = new List<CenterStructure>();

    public virtual LocationDistrict? District { get; set; }

    public virtual ICollection<LocationBlocksMl> LocationBlocksMls { get; set; } = new List<LocationBlocksMl>();

    public virtual ICollection<LocationGpMl> LocationGpMls { get; set; } = new List<LocationGpMl>();

    public virtual ICollection<LocationGp> LocationGps { get; set; } = new List<LocationGp>();

    public virtual ICollection<LocationVillageMl> LocationVillageMls { get; set; } = new List<LocationVillageMl>();

    public virtual ICollection<TblUsersGeography> TblUsersGeographies { get; set; } = new List<TblUsersGeography>();
}
