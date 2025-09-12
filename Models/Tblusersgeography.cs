using System;
using System.Collections.Generic;

namespace ChildApp_BRD.Models;

public partial class Tblusersgeography
{
    public decimal Userid { get; set; }

    public decimal? Stateid { get; set; }

    public decimal? Districtid { get; set; }

    public decimal? Blockid { get; set; }

    public decimal? Gpid { get; set; }

    public decimal? Villageid { get; set; }

    public decimal? Centerid { get; set; }

    public bool Isactive { get; set; }

    public DateOnly Createdat { get; set; }

    public decimal Createdby { get; set; }

    public DateOnly? Updatedat { get; set; }

    public decimal? Updatedby { get; set; }
}
