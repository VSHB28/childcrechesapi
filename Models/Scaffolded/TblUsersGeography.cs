using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

[Table("tblUsersGeography")]
public partial class tblUsersGeography
{
    [Key]
    public int MappingId { get; set; }

    public int? UserId { get; set; }

    public int? StateId { get; set; }

    public int? DistrictId { get; set; }

    public int? BlockId { get; set; }

    public int GpId { get; set; }

    public int VillageId { get; set; }

    public int CenterId { get; set; }

    public bool? IsActive { get; set; }

    public DateOnly? CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateOnly? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    [ForeignKey("BlockId")]
    [InverseProperty("tblUsersGeographies")]
    public virtual locationBlock? Block { get; set; }

    [ForeignKey("CenterId")]
    [InverseProperty("tblUsersGeographies")]
    public virtual centerStructure Center { get; set; } = null!;

    [ForeignKey("DistrictId")]
    [InverseProperty("tblUsersGeographies")]
    public virtual locationDistrict? District { get; set; }

    [ForeignKey("GpId")]
    [InverseProperty("tblUsersGeographies")]
    public virtual locationGP Gp { get; set; } = null!;

    [ForeignKey("StateId")]
    [InverseProperty("tblUsersGeographies")]
    public virtual locationState? State { get; set; }

    [ForeignKey("VillageId")]
    [InverseProperty("tblUsersGeographies")]
    public virtual locationVillage Village { get; set; } = null!;
}
