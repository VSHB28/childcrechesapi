using System;
using System.Collections.Generic;

namespace ChildApp_BRD.Models;

public partial class Tbluser
{
    public int Userid { get; set; }

    public decimal Partnerid { get; set; }

    public decimal Roleid { get; set; }

    public string Username { get; set; } = null!;

    public string Email { get; set; } = null!;

    public bool Isemailverified { get; set; }

    public string? Mobilenumber { get; set; }

    public bool Ismobileverified { get; set; }

    public decimal? Otpemail { get; set; }

    public decimal? Otpmobile { get; set; }

    public string Passwordhash { get; set; } = null!;

    public string Salt { get; set; } = null!;

    public bool Isactive { get; set; }

    public bool Isotpused { get; set; }

    public bool? Isloggedin { get; set; }

    public DateOnly? Passwordresetdate { get; set; }

    public DateTime? Lastlogindate { get; set; }

    public decimal? Numberoflogin { get; set; }

    public decimal? Wrongloginattempts { get; set; }

    public DateOnly Createdat { get; set; }

    public decimal Createdby { get; set; }

    public DateOnly? Updatedat { get; set; }

    public decimal? Updatedby { get; set; }
}
