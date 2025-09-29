using System;
using System.Collections.Generic;

namespace ChildApp_BRD.Models;

public partial class TblPendingRegistrationId
{
    public int PendingRegistrationId { get; set; }

    public string? UserName { get; set; }

    public string? Email { get; set; }

    public string? MobileNumber { get; set; }

    public string? PasswordHash { get; set; }

    public string? Salt { get; set; }

    public int? OtpEmail { get; set; }

    public int? OtpMobile { get; set; }

    public DateOnly? CreatedAt { get; set; }
}
