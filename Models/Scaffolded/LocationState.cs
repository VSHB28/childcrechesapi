using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

public partial class locationState
{
    [Key]
    public int StateId { get; set; }

    [StringLength(50)]
    public string? StateName { get; set; }

    [StringLength(50)]
    public string? StateCode { get; set; }

    public bool? IsActive { get; set; }

    [InverseProperty("State")]
    public virtual ICollection<locationDistrict> locationDistricts { get; set; } = new List<locationDistrict>();

    [InverseProperty("State")]
    public virtual ICollection<locationDistricts_ML> locationDistricts_MLs { get; set; } = new List<locationDistricts_ML>();

    [InverseProperty("State")]
    public virtual ICollection<locationStates_ML> locationStates_MLs { get; set; } = new List<locationStates_ML>();

    [InverseProperty("State")]
    public virtual ICollection<tblUsersGeography> tblUsersGeographies { get; set; } = new List<tblUsersGeography>();
}
