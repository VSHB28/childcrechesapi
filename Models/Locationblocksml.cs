using System;
using System.Collections.Generic;

namespace ChildApp_BRD.Models;

public partial class Locationblocksml
{
    public int Blocktranslationid { get; set; }

    public int Blockid { get; set; }

    public int Languagecode { get; set; }

    public string Blockname { get; set; } = null!;

    public virtual Locationblock Block { get; set; } = null!;
}
