using System;
using System.Collections.Generic;

namespace ChildApp_BRD.Models;

public partial class Tblpendingregistrationid
{
    public int Pendingregistrationid { get; set; }

    public string? Username { get; set; }

    public string Email { get; set; } = null!;

    public string? Mobilenumber { get; set; }

    public string Passwordhash { get; set; } = null!;

    public string? Salt { get; set; }

    public decimal? Otpemail { get; set; }

    public decimal? Otpmobile { get; set; }

    public DateOnly Createdat { get; set; }
}
