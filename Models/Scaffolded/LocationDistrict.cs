using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

[Index("StateId", Name = "IX_locationDistricts_StateId")]
public partial class locationDistrict
{
    [Key]
    public int DistrictId { get; set; }

    public int? StateId { get; set; }

    [StringLength(50)]
    public string? DistrictName { get; set; }

    [StringLength(50)]
    public string? DistrictCode { get; set; }

    public bool? IsActive { get; set; }

    [ForeignKey("StateId")]
    [InverseProperty("locationDistricts")]
    public virtual locationState? State { get; set; }

    [InverseProperty("District")]
    public virtual ICollection<locationBlock> locationBlocks { get; set; } = new List<locationBlock>();

    [InverseProperty("District")]
    public virtual ICollection<locationBlocks_ML> locationBlocks_MLs { get; set; } = new List<locationBlocks_ML>();

    [InverseProperty("District")]
    public virtual ICollection<locationDistricts_ML> locationDistricts_MLs { get; set; } = new List<locationDistricts_ML>();

    [InverseProperty("District")]
    public virtual ICollection<tblUsersGeography> tblUsersGeographies { get; set; } = new List<tblUsersGeography>();
}
