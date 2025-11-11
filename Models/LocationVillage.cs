using System;
using System.Collections.Generic;

namespace ChildCreches.Models;

public partial class LocationVillage
{
    public int VillageId { get; set; }

    public int? GpId { get; set; }

    public string? VillageName { get; set; }

    public string? VillageCode { get; set; }

    public string? PinCode { get; set; }

    public bool? IsActive { get; set; }

    public int? RegionId { get; set; }

    public int? StateId { get; set; }

    public int? DistrictId { get; set; }

    public int? BlockId { get; set; }

    public virtual ICollection<CenterStructure> CenterStructures { get; set; } = new List<CenterStructure>();

    public virtual LocationGp? Gp { get; set; }

    public virtual ICollection<LocationVillageMl> LocationVillageMls { get; set; } = new List<LocationVillageMl>();

    public virtual ICollection<TblUsersGeography> TblUsersGeographies { get; set; } = new List<TblUsersGeography>();
}
