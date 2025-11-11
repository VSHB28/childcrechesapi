using System;
using System.Collections.Generic;

namespace ChildCreches.Models;

public partial class LocationDistrictsMl
{
    public int DistrictTranslationId { get; set; }

    public string? DistrictName { get; set; }

    public int? LanguageCode { get; set; }

    public int? DistrictId { get; set; }

    public int? StateId { get; set; }

    public bool? IsActive { get; set; }

    public virtual LocationDistrict? District { get; set; }

    public virtual LocationState? State { get; set; }
}
