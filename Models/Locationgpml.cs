using System;
using System.Collections.Generic;

namespace ChildCreches.Models;

public partial class LocationGpMl
{
    public int GpTranslationId { get; set; }

    public string? GpName { get; set; }

    public int? LanguageCode { get; set; }

    public int? GpId { get; set; }

    public int? BlockId { get; set; }

    public int? StateId { get; set; }

    public int? DistrictId { get; set; }

    public bool? IsActive { get; set; }

    public virtual LocationBlock? Block { get; set; }

    public virtual LocationGp? Gp { get; set; }
}
