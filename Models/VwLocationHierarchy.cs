using System;
using System.Collections.Generic;

namespace ChildCreches.Models;

public partial class VwLocationHierarchy
{
    public int? StateId { get; set; }

    public string? StateName { get; set; }

    public int? DistrictId { get; set; }

    public string? DistrictName { get; set; }

    public int? BlockId { get; set; }

    public string? BlockName { get; set; }

    public int? GpId { get; set; }

    public string? GpName { get; set; }

    public int? VillageId { get; set; }

    public string? VillageName { get; set; }
}
