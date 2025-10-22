using System;
using System.Collections.Generic;

namespace ChildCreches.Models.Scaffolded;

public partial class MstMenu
{
    public int MenuId { get; set; }

    public string? MenuName { get; set; }

    public string? MenuUrl { get; set; }

    public string? MenuIcon { get; set; }

    public int? DisplayOrder { get; set; }

    public int? ParentMenuId { get; set; }

    public bool? IsActive { get; set; }

    public DateOnly? CreatedAt { get; set; }

    public decimal? Createdby { get; set; }

    public DateOnly? UpdatedAt { get; set; }

    public decimal? UpdatedBy { get; set; }

    public virtual ICollection<TblRoleMenu> TblRoleMenus { get; set; } = new List<TblRoleMenu>();
}
