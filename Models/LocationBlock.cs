using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildApp_BRD.Models;

[Table("location_blocks")]
[Index("DistrictId", Name = "i_x_location_blocks_district_id")]
public partial class LocationBlock
{
    [Key]
    [Column("block_id")]
    public int BlockId { get; set; }

    [Column("district_id")]
    public int DistrictId { get; set; }

    [Column("block_name")]
    [StringLength(100)]
    public string BlockName { get; set; } = null!;

    [Column("block_code")]
    [StringLength(10)]
    public string? BlockCode { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    [ForeignKey("DistrictId")]
    [InverseProperty("LocationBlocks")]
    public virtual LocationDistrict District { get; set; } = null!;

    [InverseProperty("Block")]
    public virtual ICollection<LocationVillage> LocationVillages { get; set; } = new List<LocationVillage>();
}
