using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

[Table("locationVillage")]
[Index("GpId", Name = "IX_locationVillage_GpId")]
public partial class locationVillage
{
    [Key]
    public int VillageId { get; set; }

    public int? GpId { get; set; }

    [StringLength(50)]
    public string? VillageName { get; set; }

    [StringLength(50)]
    public string? VillageCode { get; set; }

    [StringLength(50)]
    public string? PinCode { get; set; }

    public bool? IsActive { get; set; }

    public int? RegionId { get; set; }

    public int? StateId { get; set; }

    public int? DistrictId { get; set; }

    public int? BlockId { get; set; }

    [ForeignKey("GpId")]
    [InverseProperty("locationVillages")]
    public virtual locationGP? Gp { get; set; }

    [InverseProperty("Village")]
    public virtual ICollection<locationVillage_ML> locationVillage_MLs { get; set; } = new List<locationVillage_ML>();

    [InverseProperty("Village")]
    public virtual ICollection<tblUsersGeography> tblUsersGeographies { get; set; } = new List<tblUsersGeography>();
}
