using System;
using System.Collections.Generic;

namespace ChildCreches.Models;

public partial class LocationStatesMl
{
    public int StateTranslationId { get; set; }

    public string? StateName { get; set; }

    public int? LanguageCode { get; set; }

    public int? StateId { get; set; }

    public bool? IsActive { get; set; }

    public virtual LocationState? State { get; set; }
}
