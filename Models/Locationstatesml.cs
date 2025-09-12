using System;
using System.Collections.Generic;

namespace ChildApp_BRD.Models;

public partial class Locationstatesml
{
    public int Statetranslationid { get; set; }

    public int Stateid { get; set; }

    public int Languagecode { get; set; }

    public string Statename { get; set; } = null!;

    public virtual Locationstate State { get; set; } = null!;
}
