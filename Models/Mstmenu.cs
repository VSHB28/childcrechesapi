using System;
using System.Collections.Generic;

namespace ChildApp_BRD.Models;

public partial class Mstmenu
{
    public int Menuid { get; set; }

    public string? Menuname { get; set; }

    public string? Menuurl { get; set; }

    public string? Menuicon { get; set; }

    public int? Displayorder { get; set; }

    public int? Parentmenuid { get; set; }

    public bool? Isactive { get; set; }

    public DateOnly Createdat { get; set; }

    public decimal Createdby { get; set; }

    public DateOnly? Updatedat { get; set; }

    public decimal? Updatedby { get; set; }

    public virtual ICollection<Mstmenu> InverseParentmenu { get; set; } = new List<Mstmenu>();

    public virtual Mstmenu? Parentmenu { get; set; }

    public virtual ICollection<Tblrolemenu> Tblrolemenus { get; set; } = new List<Tblrolemenu>();
}
