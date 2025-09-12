using System;
using System.Collections.Generic;

namespace ChildApp_BRD.Models;

public partial class Mstorganizationstructure
{
    public string Centreid { get; set; } = null!;

    public string Centrename { get; set; } = null!;

    public bool Partnerid { get; set; }

    public string Centrelocationtypeid { get; set; } = null!;

    public decimal? Stateid { get; set; }

    public decimal? Districtid { get; set; }

    public decimal? Blockid { get; set; }

    public decimal? Gpid { get; set; }

    public decimal? Villageid { get; set; }

    public string Setting { get; set; } = null!;

    public string Subsetting { get; set; } = null!;

    public decimal Centercapacity { get; set; }

    public string Centretype { get; set; } = null!;

    public DateOnly Createddate { get; set; }

    public decimal Createdby { get; set; }

    public DateOnly? Lastupdateddate { get; set; }

    public decimal? Updatedby { get; set; }

    public bool Centrestatue { get; set; }
}
