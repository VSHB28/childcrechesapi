using System;
using System.Collections.Generic;

namespace ChildApp_BRD.Models;

public partial class Locationblock
{
    public int Blockid { get; set; }

    public int Districtid { get; set; }

    public string? Blockname { get; set; }

    public string? Blockcode { get; set; }

    public bool? Isactive { get; set; }

    public virtual Locationdistrict District { get; set; } = null!;

    public virtual ICollection<Locationblocksml> Locationblocksmls { get; set; } = new List<Locationblocksml>();

    public virtual ICollection<Locationgp> Locationgps { get; set; } = new List<Locationgp>();
}
