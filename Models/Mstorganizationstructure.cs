using System;
using System.Collections.Generic;

namespace ChildApp_BRD.Models;

public partial class Mstorganizationstructure
{
    public string Centreid { get; set; } = null!;

    public string Centrename { get; set; } = null!;

    public bool PatnerId { get; set; }

    public string Centrelocationtypeid { get; set; } = null!;

    public decimal? StateId { get; set; }

    public decimal? DistrictId { get; set; }

    public decimal? BlockId { get; set; }

    public decimal? VillageId { get; set; }

    public decimal? GpId { get; set; }

    public string Setting { get; set; } = null!;

    public string Subsetting { get; set; } = null!;

    public decimal Centercapacity { get; set; }

    public string Centretype { get; set; } = null!;

    public DateOnly Createddate { get; set; }

    public decimal CreatedBy { get; set; }

    public DateOnly? Lastupdateddate { get; set; }

    public decimal? UpdatedBy { get; set; }

    public bool Centrestatue { get; set; }
}
