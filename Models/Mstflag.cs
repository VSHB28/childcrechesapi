using System;
using System.Collections.Generic;

namespace ChildApp_BRD.Models;

public partial class Mstflag
{
    public int Id { get; set; }

    public int Flagcode { get; set; }

    public string Flagname { get; set; } = null!;

    public virtual ICollection<Flagvalue> Flagvalues { get; set; } = new List<Flagvalue>();
}
