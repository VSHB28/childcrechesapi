using System;
using System.Collections.Generic;

namespace ChildCreches.Models;

public partial class LocationBlocksMl
{
    public int BlockTranslationId { get; set; }

    public string? BlockName { get; set; }

    public int? LanguageCode { get; set; }

    public int? BlockId { get; set; }

    public int? DistrictId { get; set; }

    public int? StateId { get; set; }

    public bool? IsActive { get; set; }

    public virtual LocationBlock? Block { get; set; }

    public virtual LocationDistrict? District { get; set; }
}
