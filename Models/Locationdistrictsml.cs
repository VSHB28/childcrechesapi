using System;
using System.Collections.Generic;

namespace ChildApp_BRD.Models;

public partial class LocationDistrictsMl
{
    public int Districttranslationid { get; set; }

    public string? DistrictName { get; set; }

    public int? Languagecode { get; set; }

    public int? DistrictId { get; set; }

    public int? StateId { get; set; }

    public virtual LocationDistrict? District { get; set; }

    public virtual LocationState? State { get; set; }
}
