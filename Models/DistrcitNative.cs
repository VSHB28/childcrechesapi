using System;
using System.Collections.Generic;

namespace ChildCreches.Models;

public partial class DistrcitNative
{
    public int DistrictTranslationId { get; set; }

    public int DistrictId { get; set; }

    public int StateId { get; set; }

    public int LanguageCode { get; set; }

    public string DistrictName { get; set; } = null!;

    public virtual LocationDistrict District { get; set; } = null!;

    public virtual LocationState State { get; set; } = null!;
}
