using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

public partial class mstMenu
{
    [Key]
    public int menu_id { get; set; }

    [StringLength(100)]
    public string? menu_name { get; set; }

    [StringLength(255)]
    public string? menu_url { get; set; }

    [StringLength(100)]
    public string? menu_icon { get; set; }

    public int? display_order { get; set; }

    public int? parent_menu_id { get; set; }

    public bool? is_active { get; set; }

    public DateOnly? createdAt { get; set; }

    [Precision(18, 0)]
    public decimal? createdby { get; set; }

    public DateOnly? updatedAt { get; set; }

    [Precision(18, 0)]
    public decimal? updatedBy { get; set; }

    [InverseProperty("menu")]
    public virtual ICollection<tblRoleMenu> tblRoleMenus { get; set; } = new List<tblRoleMenu>();
}
