using System;
using System.Collections.Generic;

namespace ChildApp_BRD.Models;

public partial class Locationdistrictsml
{
    public int Districttranslationid { get; set; }

    public int Districtid { get; set; }

    public int? Stateid { get; set; }

    public int Languagecode { get; set; }

    public string Districtname { get; set; } = null!;

    public virtual Locationdistrict District { get; set; } = null!;
}
