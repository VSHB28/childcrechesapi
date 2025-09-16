using System;
using System.Collections.Generic;

namespace ChildApp_BRD.Models;

public partial class Locationgpml
{
    public int Villagetranslationid { get; set; }

    public int Villageid { get; set; }

    public int? Blockid { get; set; }

    public int? Districtid { get; set; }

    public int? Stateid { get; set; }

    public int Languagecode { get; set; }

    public string Villagename { get; set; } = null!;

    public virtual Locationgp Village { get; set; } = null!;
}
