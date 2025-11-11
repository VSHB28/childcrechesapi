using System;
using System.Collections.Generic;

namespace ChildCreches.Models;

public partial class Tbllanguage
{
    public int Languageid { get; set; }

    public string Languagename { get; set; } = null!;

    public string Languagecode { get; set; } = null!;

    public bool? Isactive { get; set; }

    public DateTime? Createdat { get; set; }

    public string? Createdby { get; set; }

    public DateTime? Updatedat { get; set; }

    public string? Updatedby { get; set; }
}
