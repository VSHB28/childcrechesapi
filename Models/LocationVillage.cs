using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildApp_BRD.Models;

[Table("location_villages")]
[Index("BlockId", Name = "i_x_location_villages_block_id")]
public partial class LocationVillage
{
    [Key]
    [Column("village_id")]
    public int VillageId { get; set; }

    [Column("block_id")]
    public int BlockId { get; set; }

    [Column("village_name")]
    [StringLength(100)]
    public string VillageName { get; set; } = null!;

    [Column("village_code")]
    [StringLength(10)]
    public string? VillageCode { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    [ForeignKey("BlockId")]
    [InverseProperty("LocationVillages")]
    public virtual LocationBlock Block { get; set; } = null!;
}
