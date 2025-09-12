using System;
using System.Collections.Generic;

namespace ChildApp_BRD.Models;

public partial class Tblrolemenu
{
    public int Rolemenuid { get; set; }

    public int Roleid { get; set; }

    public int Menuid { get; set; }

    public bool? Canview { get; set; }

    public bool? Cancreate { get; set; }

    public bool? Canedit { get; set; }

    public bool? Candelete { get; set; }

    public DateOnly Createdat { get; set; }

    public decimal Createdby { get; set; }

    public DateOnly? Updatedat { get; set; }

    public decimal? Updatedby { get; set; }

    public virtual Mstmenu Menu { get; set; } = null!;

    public virtual Mstrole Role { get; set; } = null!;
}
