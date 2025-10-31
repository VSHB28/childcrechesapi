using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

public partial class mstRole
{
    [Key]
    public int roleId { get; set; }

    [StringLength(50)]
    public string? roleName { get; set; }

    public bool? isActive { get; set; }

    [InverseProperty("role")]
    public virtual ICollection<tblRoleMenu> tblRoleMenus { get; set; } = new List<tblRoleMenu>();
}
