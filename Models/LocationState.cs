using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildApp_BRD.Models;

[Table("location_states")]
public partial class LocationState
{
    [Key]
    [Column("state_id")]
    public int StateId { get; set; }

    [Column("state_name")]
    [StringLength(100)]
    public string StateName { get; set; } = null!;

    [Column("state_code")]
    [StringLength(10)]
    public string? StateCode { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    [InverseProperty("State")]
    public virtual ICollection<LocationDistrict> LocationDistricts { get; set; } = new List<LocationDistrict>();
}
