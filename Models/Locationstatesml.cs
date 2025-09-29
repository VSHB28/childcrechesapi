using System;
using System.Collections.Generic;

namespace ChildApp_BRD.Models;

public partial class LocationStatesMl
{
    public int Statetranslationid { get; set; }

    public string? StateName { get; set; }

    public int? LanguageCode { get; set; }

    public int? StateId { get; set; }

    public virtual LocationState? State { get; set; }
}
