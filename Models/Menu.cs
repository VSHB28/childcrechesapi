using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildApp_BRD.Models;

[Table("menus")]
[Index("ParentMenuId", Name = "i_x_menus_parent_menu_id")]
public partial class Menu
{
    [Key]
    [Column("menu_id")]
    public int MenuId { get; set; }

    [Column("menu_name")]
    [StringLength(100)]
    public string MenuName { get; set; } = null!;

    [Column("menu_url")]
    [StringLength(255)]
    public string? MenuUrl { get; set; }

    [Column("menu_icon")]
    [StringLength(50)]
    public string? MenuIcon { get; set; }

    [Column("parent_menu_id")]
    public int? ParentMenuId { get; set; }

    [Column("display_order")]
    public int DisplayOrder { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    [InverseProperty("ParentMenu")]
    public virtual ICollection<Menu> InverseParentMenu { get; set; } = new List<Menu>();

    [ForeignKey("ParentMenuId")]
    [InverseProperty("InverseParentMenu")]
    public virtual Menu? ParentMenu { get; set; }

    [InverseProperty("Menu")]
    public virtual ICollection<RoleMenu> RoleMenus { get; set; } = new List<RoleMenu>();

    [InverseProperty("Menu")]
    public virtual ICollection<UserMenu> UserMenus { get; set; } = new List<UserMenu>();
}
