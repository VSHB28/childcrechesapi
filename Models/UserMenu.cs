using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildApp_BRD.Models;

[Table("user_menus")]
[Index("MenuId", Name = "i_x_user_menus_menu_id")]
[Index("UserId", Name = "i_x_user_menus_user_id")]
public partial class UserMenu
{
    [Key]
    [Column("user_menu_id")]
    public int UserMenuId { get; set; }

    [Column("user_id")]
    public int UserId { get; set; }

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
    [InverseProperty("UserMenus")]
    public virtual Menu Menu { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("UserMenus")]
    public virtual User User { get; set; } = null!;
}
