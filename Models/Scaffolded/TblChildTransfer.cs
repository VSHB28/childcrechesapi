using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

[Table("tblChildTransfer")]
[Index("childId", Name = "IX_tblChildTransfer_childId")]
[Index("currentCategory", Name = "IX_tblChildTransfer_currentCategory")]
[Index("currentCenterId", Name = "IX_tblChildTransfer_currentCenterId")]
[Index("newCategory", Name = "IX_tblChildTransfer_newCategory")]
[Index("newCenterId", Name = "IX_tblChildTransfer_newCenterId")]
public partial class tblChildTransfer
{
    [Key]
    public int childTrackingId { get; set; }

    [StringLength(50)]
    public string? childId { get; set; }

    [StringLength(50)]
    public string? childTrakingID { get; set; }

    public int? currentCategory { get; set; }

    public int? newCategory { get; set; }

    public DateOnly? transferDate { get; set; }

    public int? currentCenterId { get; set; }

    public int? newCenterId { get; set; }

    public DateOnly? createdDate { get; set; }

    public int? createdBy { get; set; }

    public DateOnly? lastUpdatedDate { get; set; }

    public int? updatedBy { get; set; }

    [StringLength(20)]
    public string? centreStatus { get; set; }

    [ForeignKey("childId")]
    [InverseProperty("tblChildTransfers")]
    public virtual childRegistrationAdmission? child { get; set; }

    [ForeignKey("currentCategory")]
    [InverseProperty("tblChildTransfercurrentCategoryNavigations")]
    public virtual tblChildCategory? currentCategoryNavigation { get; set; }

    [ForeignKey("newCategory")]
    [InverseProperty("tblChildTransfernewCategoryNavigations")]
    public virtual tblChildCategory? newCategoryNavigation { get; set; }
}
