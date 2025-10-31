using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

[Table("locationGP")]
[Index("BlockId", Name = "IX_locationGP_BlockId")]
public partial class locationGP
{
    [Key]
    public int GpId { get; set; }

    public int? BlockId { get; set; }

    [StringLength(50)]
    public string? GpName { get; set; }

    [StringLength(50)]
    public string? GpCode { get; set; }

    [StringLength(50)]
    public string? PinCode { get; set; }

    public bool? IsActive { get; set; }

    public int? RegionId { get; set; }

    public int? StateId { get; set; }

    public int? DistrictId { get; set; }

    [ForeignKey("BlockId")]
    [InverseProperty("locationGPs")]
    public virtual locationBlock? Block { get; set; }

    [InverseProperty("Gp")]
    public virtual ICollection<locationGP_ML> locationGP_MLs { get; set; } = new List<locationGP_ML>();

    [InverseProperty("Gp")]
    public virtual ICollection<locationVillage_ML> locationVillage_MLs { get; set; } = new List<locationVillage_ML>();

    [InverseProperty("Gp")]
    public virtual ICollection<locationVillage> locationVillages { get; set; } = new List<locationVillage>();

    [InverseProperty("Gp")]
    public virtual ICollection<tblUsersGeography> tblUsersGeographies { get; set; } = new List<tblUsersGeography>();
}
