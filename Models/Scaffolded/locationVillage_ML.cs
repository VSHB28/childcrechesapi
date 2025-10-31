using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

[Table("locationVillage_ML")]
[Index("BlockId", Name = "IX_locationVillage_ML_BlockId")]
[Index("GpId", Name = "IX_locationVillage_ML_GpId")]
[Index("VillageId", Name = "IX_locationVillage_ML_VillageId")]
public partial class locationVillage_ML
{
    [Key]
    public int VillageTranslationId { get; set; }

    [StringLength(50)]
    public string? VillageName { get; set; }

    public int? LanguageCode { get; set; }

    public int? VillageId { get; set; }

    public int? BlockId { get; set; }

    public int? GpId { get; set; }

    public int? StateId { get; set; }

    public int? DistrictId { get; set; }

    [ForeignKey("BlockId")]
    [InverseProperty("locationVillage_MLs")]
    public virtual locationBlock? Block { get; set; }

    [ForeignKey("GpId")]
    [InverseProperty("locationVillage_MLs")]
    public virtual locationGP? Gp { get; set; }

    [ForeignKey("VillageId")]
    [InverseProperty("locationVillage_MLs")]
    public virtual locationVillage? Village { get; set; }
}
