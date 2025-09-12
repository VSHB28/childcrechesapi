using System;
using System.Collections.Generic;

namespace ChildApp_BRD.Models;

public partial class Flagvaluesml
{
    public int Id { get; set; }

    public int Flagvalueid { get; set; }

    public int Languagecode { get; set; }

    public string Translatedvalue { get; set; } = null!;

    public virtual Flagvalue Flagvalue { get; set; } = null!;
}
