using System;
using System.Collections.Generic;

namespace ChildCreches.Models;

public partial class LocationStatesMl
{
    public int Statetranslationid { get; set; }

    public string? StateName { get; set; }

    public int? Languagecode { get; set; }

    public int? Stateid { get; set; }

    public virtual LocationState? State { get; set; }
}
