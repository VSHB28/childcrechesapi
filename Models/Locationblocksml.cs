using System;
using System.Collections.Generic;

namespace ChildCreches.Models;

public partial class LocationBlocksMl
{
    public int Blocktranslationid { get; set; }

    public string? BlockName { get; set; }

    public int? Languagecode { get; set; }

    public int? BlockId { get; set; }

    public int? DistrictId { get; set; }

    public virtual LocationBlock? Block { get; set; }

    public virtual LocationDistrict? District { get; set; }
}
