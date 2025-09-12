using System;
using System.Collections.Generic;

namespace ChildApp_BRD.Models;

public partial class Mstrole
{
    public int Roleid { get; set; }

    public string? Rolename { get; set; }

    public bool? Isactive { get; set; }

    public virtual ICollection<Tblrolemenu> Tblrolemenus { get; set; } = new List<Tblrolemenu>();
}
