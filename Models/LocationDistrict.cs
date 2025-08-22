using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildApp_BRD.Models;

[Table("location_districts")]
[Index("StateId", Name = "i_x_location_districts_state_id")]
public partial class LocationDistrict
{
    [Key]
    [Column("district_id")]
    public int DistrictId { get; set; }

    [Column("state_id")]
    public int StateId { get; set; }

    [Column("district_name")]
    [StringLength(100)]
    public string DistrictName { get; set; } = null!;

    [Column("district_code")]
    [StringLength(10)]
    public string? DistrictCode { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    [InverseProperty("District")]
    public virtual ICollection<LocationBlock> LocationBlocks { get; set; } = new List<LocationBlock>();

    [ForeignKey("StateId")]
    [InverseProperty("LocationDistricts")]
    public virtual LocationState State { get; set; } = null!;
}
