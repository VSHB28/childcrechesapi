using System;
using System.Collections.Generic;

namespace ChildApp_BRD.Models;

public partial class LocationGpMl
{
    public int Gptranslationid { get; set; }

    public string? GpName { get; set; }

    public int? LanguageCode { get; set; }

    public int? VillageId { get; set; }

    public int? BlockId { get; set; }

    public virtual LocationBlock? Block { get; set; }

    public virtual LocationGp? Gp { get; set; }
}
