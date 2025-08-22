using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildApp_BRD.Models;

[Table("role_menus")]
[Index("MenuId", Name = "i_x_role_menus_menu_id")]
[Index("RoleId", Name = "i_x_role_menus_role_id")]
public partial class RoleMenu
{
    [Key]
    [Column("role_menu_id")]
    public int RoleMenuId { get; set; }

    [Column("role_id")]
    public int RoleId { get; set; }

    [Column("menu_id")]
    public int MenuId { get; set; }

    [Column("can_view")]
    public bool CanView { get; set; }

    [Column("can_create")]
    public bool CanCreate { get; set; }

    [Column("can_edit")]
    public bool CanEdit { get; set; }

    [Column("can_delete")]
    public bool CanDelete { get; set; }

    [Column("assigned_at")]
    public DateTime AssignedAt { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; }

    [ForeignKey("MenuId")]
    [InverseProperty("RoleMenus")]
    public virtual Menu Menu { get; set; } = null!;

    [ForeignKey("RoleId")]
    [InverseProperty("RoleMenus")]
    public virtual Role Role { get; set; } = null!;
}
