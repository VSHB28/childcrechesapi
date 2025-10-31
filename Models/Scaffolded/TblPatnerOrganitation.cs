using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

[Table("tblPatnerOrganitation")]
public partial class tblPatnerOrganitation
{
    [Key]
    public int patnerId { get; set; }

    [StringLength(50)]
    public string? patnerCode { get; set; }

    [StringLength(100)]
    public string? patnerName { get; set; }

    public int? patnerType { get; set; }

    [StringLength(100)]
    public string? email { get; set; }

    [StringLength(15)]
    public string? mobileNumber { get; set; }

    [StringLength(10)]
    public string? isActive { get; set; }

    public DateOnly? createdDate { get; set; }

    public int? createdBy { get; set; }

    public DateOnly? lastUpdatedDate { get; set; }

    public int? updatedBy { get; set; }

    public int? centreStatus { get; set; }

    [InverseProperty("partner")]
    public virtual ICollection<centerStructure> centerStructures { get; set; } = new List<centerStructure>();
}
