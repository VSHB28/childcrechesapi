using System;
using System.Collections.Generic;

namespace ChildCreches.Models;

public partial class MstMobileMenu
{
    public int Valueid { get; set; }

    public int MenuId { get; set; }

    public string? MenuName { get; set; }

    public string? MenuUrl { get; set; }

    public string? MenuIcon { get; set; }

    public int? DisplayOrder { get; set; }

    public int? ParentMenuId { get; set; }

    public bool? IsActive { get; set; }

    public int? LanguageId { get; set; }
}
