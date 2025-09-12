using System;
using System.Collections.Generic;

namespace ChildApp_BRD.Models;

public partial class Flagvalue
{
    public int Id { get; set; }

    public int Valueid { get; set; }

    public string Value { get; set; } = null!;

    public int Flagcode { get; set; }

    public bool? Isdeleted { get; set; }

    public int? Sequence { get; set; }

    public virtual Mstflag FlagcodeNavigation { get; set; } = null!;

    public virtual ICollection<Flagvaluesml> Flagvaluesmls { get; set; } = new List<Flagvaluesml>();
}
