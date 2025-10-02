using System;
using System.Collections.Generic;

namespace ChildCreches.Models;

public partial class LocationGpMl
{
    public int Gptranslationid { get; set; }

    public string? GpName { get; set; }

    public int? Languagecode { get; set; }

    public int? GpId { get; set; }

    public int? BlockId { get; set; }

    public virtual LocationBlock? Block { get; set; }

    public virtual LocationGp? Gp { get; set; }
}
