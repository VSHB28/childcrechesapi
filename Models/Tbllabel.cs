using System;
using System.Collections.Generic;

namespace ChildCreches.Models;

public partial class Tbllabel
{
    public int Id { get; set; }

    public int Labelmasterid { get; set; }

    public string Lblkey { get; set; } = null!;

    public string Labelvalue { get; set; } = null!;

    public bool Isactive { get; set; }

    public int Languageid { get; set; }

    public string? Icon { get; set; }
}
