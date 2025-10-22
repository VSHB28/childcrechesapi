using System;
using System.Collections.Generic;

namespace ChildCreches.Models.Scaffolded;

public partial class TblPendingRegistration
{
    public int PendingRegistrationId { get; set; }

    public string UserName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public long? MobileNumber { get; set; }

    public string PasswordHash { get; set; } = null!;

    public string? Salt { get; set; }

    public int? OtpEmail { get; set; }

    public int? OtpMobile { get; set; }

    public DateTime CreatedAt { get; set; }
}
