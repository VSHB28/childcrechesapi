using System;
using System.Collections.Generic;

namespace ChildApp_BRD.Models;

public partial class Locationdistrict
{
    public int Districtid { get; set; }

    public int Stateid { get; set; }

    public string? Districtname { get; set; }

    public string? Districtcode { get; set; }

    public bool? Isactive { get; set; }

    public virtual ICollection<Locationblock> Locationblocks { get; set; } = new List<Locationblock>();

    public virtual ICollection<Locationdistrictsml> Locationdistrictsmls { get; set; } = new List<Locationdistrictsml>();

    public virtual Locationstate State { get; set; } = null!;
}
