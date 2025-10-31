using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

[Index("menuId", Name = "IX_tblRoleMenus_menuId")]
[Index("roleId", Name = "IX_tblRoleMenus_roleId")]
public partial class tblRoleMenu
{
    [Key]
    public int roleMenuId { get; set; }

    public int? roleId { get; set; }

    public int? menuId { get; set; }

    public bool? canView { get; set; }

    public bool? canCreate { get; set; }

    public bool? canEdit { get; set; }

    public bool? canDelete { get; set; }

    public DateOnly? createdAt { get; set; }

    [Precision(18, 0)]
    public decimal? createdby { get; set; }

    public DateOnly? updatedAt { get; set; }

    [Precision(18, 0)]
    public decimal? updatedBy { get; set; }

    [ForeignKey("menuId")]
    [InverseProperty("tblRoleMenus")]
    public virtual mstMenu? menu { get; set; }

    [ForeignKey("roleId")]
    [InverseProperty("tblRoleMenus")]
    public virtual mstRole? role { get; set; }
}
