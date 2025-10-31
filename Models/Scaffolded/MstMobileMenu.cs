using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

public partial class mstMobileMenu
{
    public int MenuId { get; set; }

    [StringLength(100)]
    public string? MenuName { get; set; }

    [StringLength(255)]
    public string? MenuUrl { get; set; }

    [StringLength(100)]
    public string? MenuIcon { get; set; }

    public int? DisplayOrder { get; set; }

    public int? ParentMenuId { get; set; }

    public bool? IsActive { get; set; }

    public int? languageId { get; set; }

    [Key]
    public int Valueid { get; set; }
}
