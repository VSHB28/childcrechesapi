using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

[Index("Action", Name = "IX_AuditLogs_Action")]
[Index("UserId", "CreatedAt", Name = "IX_AuditLogs_UserId_CreatedAt")]
public partial class AuditLog
{
    [Key]
    public int Id { get; set; }

    public int? UserId { get; set; }

    [StringLength(100)]
    public string Action { get; set; } = null!;

    public string? PayloadJson { get; set; }

    [Column(TypeName = "timestamp without time zone")]
    public DateTime CreatedAt { get; set; }

    [StringLength(100)]
    public string? TableName { get; set; }

    [StringLength(50)]
    public string? RecordId { get; set; }

    [StringLength(45)]
    public string? IpAddress { get; set; }

    [StringLength(500)]
    public string? UserAgent { get; set; }
}
