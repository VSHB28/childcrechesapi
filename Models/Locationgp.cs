using System;
using System.Collections.Generic;

namespace ChildApp_BRD.Models;

public partial class Locationgp
{
    public int Villageid { get; set; }

    public int Blockid { get; set; }

    public string? Villagename { get; set; }

    public string? Villagecode { get; set; }

    public string? Pincode { get; set; }

    public bool? Isactive { get; set; }

    public virtual Locationblock Block { get; set; } = null!;

    public virtual ICollection<Locationgpml> Locationgpmls { get; set; } = new List<Locationgpml>();
}
