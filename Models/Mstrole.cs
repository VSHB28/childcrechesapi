using System;
using System.Collections.Generic;

namespace ChildApp_BRD.Models;

public partial class MstRole
{
    public int RoleId { get; set; }

    public string? RoleName { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<TblRoleMenu> TblRoleMenus { get; set; } = new List<TblRoleMenu>();

    public virtual ICollection<TblUser> TblUsers { get; set; } = new List<TblUser>();
}
