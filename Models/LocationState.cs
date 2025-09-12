using System;
using System.Collections.Generic;

namespace ChildApp_BRD.Models;

public partial class Locationstate
{
    public int Stateid { get; set; }

    public string Statename { get; set; } = null!;

    public string Statecode { get; set; } = null!;

    public bool Isactive { get; set; }

    public virtual ICollection<Locationdistrict> Locationdistricts { get; set; } = new List<Locationdistrict>();
}
