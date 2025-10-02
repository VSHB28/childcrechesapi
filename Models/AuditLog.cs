using System;
using System.Collections.Generic;

namespace ChildCreches.Models;

public partial class AuditLog
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public string Action { get; set; } = null!;

    public string? PayloadJson { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? TableName { get; set; }

    public string? RecordId { get; set; }

    public string? IpAddress { get; set; }

    public string? UserAgent { get; set; }

    public virtual TblUser? User { get; set; }
}
