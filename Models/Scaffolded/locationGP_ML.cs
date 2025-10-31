using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

[Table("locationGP_ML")]
[Index("BlockId", Name = "IX_locationGP_ML_BlockId")]
[Index("GpId", Name = "IX_locationGP_ML_GpId")]
public partial class locationGP_ML
{
    [Key]
    public int GpTranslationId { get; set; }

    [StringLength(50)]
    public string? GpName { get; set; }

    public int? LanguageCode { get; set; }

    public int? GpId { get; set; }

    public int? BlockId { get; set; }

    public int? StateId { get; set; }

    public int? DistrictId { get; set; }

    [ForeignKey("BlockId")]
    [InverseProperty("locationGP_MLs")]
    public virtual locationBlock? Block { get; set; }

    [ForeignKey("GpId")]
    [InverseProperty("locationGP_MLs")]
    public virtual locationGP? Gp { get; set; }
}
