using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

[Index("EmailOrPhone", "Purpose", "ExpiresAt", Name = "IX_OtpCaches_EmailOrPhone_Purpose_ExpiresAt")]
public partial class OtpCache
{
    [Key]
    public int Id { get; set; }

    [StringLength(255)]
    public string EmailOrPhone { get; set; } = null!;

    [StringLength(10)]
    public string Code { get; set; } = null!;

    [Column(TypeName = "timestamp without time zone")]
    public DateTime ExpiresAt { get; set; }

    public bool IsUsed { get; set; }

    [Column(TypeName = "timestamp without time zone")]
    public DateTime CreatedAt { get; set; }

    [StringLength(50)]
    public string? Purpose { get; set; }

    public int? UserId { get; set; }
}
