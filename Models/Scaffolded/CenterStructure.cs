using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

[Table("centerStructure")]
[Index("blockId", Name = "IX_centerStructure_blockId")]
[Index("districtId", Name = "IX_centerStructure_districtId")]
[Index("gpId", Name = "IX_centerStructure_gpId")]
[Index("partnerId", Name = "IX_centerStructure_partnerId")]
[Index("stateId", Name = "IX_centerStructure_stateId")]
[Index("villageId", Name = "IX_centerStructure_villageId")]
public partial class centerStructure
{
    [Key]
    public int centreId { get; set; }

    [StringLength(50)]
    public string? centreCode { get; set; }

    [StringLength(100)]
    public string? centreName { get; set; }

    public int? partnerId { get; set; }

    public int? centreRegionId { get; set; }

    public int? centerModelTypeId { get; set; }

    public int? stateId { get; set; }

    public int? districtId { get; set; }

    public int? blockId { get; set; }

    public int? gpId { get; set; }

    public int? villageId { get; set; }

    public int? centerSetting { get; set; }

    public int? centerSubSetting { get; set; }

    public int? centerCapacity { get; set; }

    public DateOnly? createdDate { get; set; }

    public int? createdBy { get; set; }

    public DateOnly? lastUpdatedDate { get; set; }

    public int? updatedBy { get; set; }

    [StringLength(20)]
    public string? centreStatus { get; set; }

    public bool isactive { get; set; }

    public bool isdeleted { get; set; }

    [ForeignKey("partnerId")]
    [InverseProperty("centerStructures")]
    public virtual tblPatnerOrganitation? partner { get; set; }

    [InverseProperty("Center")]
    public virtual ICollection<tblUsersGeography> tblUsersGeographies { get; set; } = new List<tblUsersGeography>();
}
