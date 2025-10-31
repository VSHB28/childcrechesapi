using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

[Table("locationDistricts_ML")]
[Index("DistrictId", Name = "IX_locationDistricts_ML_DistrictId")]
[Index("StateId", Name = "IX_locationDistricts_ML_StateId")]
public partial class locationDistricts_ML
{
    [Key]
    public int DistrictTranslationId { get; set; }

    [StringLength(50)]
    public string? DistrictName { get; set; }

    public int? LanguageCode { get; set; }

    public int? DistrictId { get; set; }

    public int? StateId { get; set; }

    [ForeignKey("DistrictId")]
    [InverseProperty("locationDistricts_MLs")]
    public virtual locationDistrict? District { get; set; }

    [ForeignKey("StateId")]
    [InverseProperty("locationDistricts_MLs")]
    public virtual locationState? State { get; set; }
}
