using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildApp_BRD.Models;

[Table("verification_codes")]
[Index("ExpiresAt", Name = "idx_verification_expires_at")]
[Index("Identifier", "VerificationType", Name = "idx_verification_identifier_type")]
public partial class VerificationCode
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("identifier")]
    [StringLength(255)]
    public string Identifier { get; set; } = null!;

    [Column("verification_type")]
    [StringLength(20)]
    public string VerificationType { get; set; } = null!;

    [Column("code")]
    [StringLength(6)]
    public string Code { get; set; } = null!;

    [Column("created_at")]
    public DateTime? CreatedAt { get; set; }

    [Column("expires_at")]
    public DateTime ExpiresAt { get; set; }

    [Column("is_used")]
    public bool? IsUsed { get; set; }

    [Column("used_at")]
    public DateTime? UsedAt { get; set; }

    [Column("attempts")]
    public int? Attempts { get; set; }

    [Column("max_attempts")]
    public int? MaxAttempts { get; set; }

    [Column("last_resent_at")]
    public DateTime? LastResentAt { get; set; }
}
