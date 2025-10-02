using System;
using System.Collections.Generic;

namespace ChildCreches.Models;

public partial class OtpCache
{
    public int Id { get; set; }

    public string EmailOrPhone { get; set; } = null!;

    public string Code { get; set; } = null!;

    public DateTime ExpiresAt { get; set; }

    public bool IsUsed { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? Purpose { get; set; }

    public int? UserId { get; set; }

    public virtual TblUser? User { get; set; }
}
