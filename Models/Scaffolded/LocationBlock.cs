using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

[Index("DistrictId", Name = "IX_locationBlocks_DistrictId")]
public partial class locationBlock
{
    [Key]
    public int BlockId { get; set; }

    [StringLength(50)]
    public string? BlockName { get; set; }

    [StringLength(50)]
    public string? BlockCode { get; set; }

    public bool? IsActive { get; set; }

    public int? RegionId { get; set; }

    public int? DistrictId { get; set; }

    public int? StateId { get; set; }

    [ForeignKey("DistrictId")]
    [InverseProperty("locationBlocks")]
    public virtual locationDistrict? District { get; set; }

    [InverseProperty("Block")]
    public virtual ICollection<locationBlocks_ML> locationBlocks_MLs { get; set; } = new List<locationBlocks_ML>();

    [InverseProperty("Block")]
    public virtual ICollection<locationGP_ML> locationGP_MLs { get; set; } = new List<locationGP_ML>();

    [InverseProperty("Block")]
    public virtual ICollection<locationGP> locationGPs { get; set; } = new List<locationGP>();

    [InverseProperty("Block")]
    public virtual ICollection<locationVillage_ML> locationVillage_MLs { get; set; } = new List<locationVillage_ML>();

    [InverseProperty("Block")]
    public virtual ICollection<tblUsersGeography> tblUsersGeographies { get; set; } = new List<tblUsersGeography>();
}
