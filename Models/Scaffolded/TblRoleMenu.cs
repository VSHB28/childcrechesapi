using System;
using System.Collections.Generic;

namespace ChildCreches.Models.Scaffolded;

public partial class TblRoleMenu
{
    public int RoleMenuId { get; set; }

    public int? RoleId { get; set; }

    public int? MenuId { get; set; }

    public bool? CanView { get; set; }

    public bool? CanCreate { get; set; }

    public bool? CanEdit { get; set; }

    public bool? CanDelete { get; set; }

    public DateOnly? CreatedAt { get; set; }

    public decimal? Createdby { get; set; }

    public DateOnly? UpdatedAt { get; set; }

    public decimal? UpdatedBy { get; set; }

    public virtual MstMenu? Menu { get; set; }

    public virtual MstRole? Role { get; set; }
}
