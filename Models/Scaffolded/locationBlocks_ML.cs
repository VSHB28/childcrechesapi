using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

[Table("locationBlocks_ML")]
[Index("BlockId", Name = "IX_locationBlocks_ML_BlockId")]
[Index("DistrictId", Name = "IX_locationBlocks_ML_DistrictId")]
public partial class locationBlocks_ML
{
    [Key]
    public int BlockTranslationId { get; set; }

    [StringLength(50)]
    public string? BlockName { get; set; }

    public int? LanguageCode { get; set; }

    public int? BlockId { get; set; }

    public int? DistrictId { get; set; }

    public int? StateId { get; set; }

    [ForeignKey("BlockId")]
    [InverseProperty("locationBlocks_MLs")]
    public virtual locationBlock? Block { get; set; }

    [ForeignKey("DistrictId")]
    [InverseProperty("locationBlocks_MLs")]
    public virtual locationDistrict? District { get; set; }
}
