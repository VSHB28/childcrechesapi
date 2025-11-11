using System;
using System.Collections.Generic;

namespace ChildCreches.Models;

public partial class StateNative
{
    public int StateTranslationId { get; set; }

    public int StateId { get; set; }

    public int LanguageCode { get; set; }

    public string StateName { get; set; } = null!;

    public virtual LocationState State { get; set; } = null!;
}
