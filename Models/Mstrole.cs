using System;
using System.Collections.Generic;

namespace ChildCreches.Models;

public partial class MstRole
{
    public int RoleId { get; set; }

    public string? RoleName { get; set; }

    public string? RoleDescription { get; set; }

    public bool? IsActive { get; set; }

    public DateOnly? CreatedAt { get; set; }

    public decimal? CreatedBy { get; set; }

    public DateOnly? UpdatedAt { get; set; }

    public decimal? UpdatedBy { get; set; }

    public virtual ICollection<TblRoleMenu> TblRoleMenus { get; set; } = new List<TblRoleMenu>();
}
