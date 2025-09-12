using System;
using System.Collections.Generic;

namespace ChildApp_BRD.Models;

public partial class Locationstate
{
    public int Stateid { get; set; }

    public string Statecode { get; set; } = null!;

    public string Statenode { get; set; } = null!;

    public bool Isactive { get; set; }

    public virtual ICollection<Locationdistrict> Locationdistricts { get; set; } = new List<Locationdistrict>();

    public virtual ICollection<Locationstatesml> Locationstatesmls { get; set; } = new List<Locationstatesml>();
}
