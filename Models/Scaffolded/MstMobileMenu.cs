using System;
using System.Collections.Generic;

namespace ChildCreches.Models.Scaffolded;

public partial class MstMobileMenu
{
    public int MenuId { get; set; }

    public string? MenuName { get; set; }

    public string? MenuUrl { get; set; }

    public string? MenuIcon { get; set; }

    public int? DisplayOrder { get; set; }

    public int? ParentMenuId { get; set; }

    public bool? IsActive { get; set; }

    public int? LanguageId { get; set; }

    public int Valueid { get; set; }
}
