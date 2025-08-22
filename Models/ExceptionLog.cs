using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildApp_BRD.Models;

[Table("exception_logs")]
[Index("UserId", Name = "i_x_exception_logs_user_id")]
public partial class ExceptionLog
{
    [Key]
    [Column("exception_log_id")]
    public int ExceptionLogId { get; set; }

    [Column("user_id")]
    public int? UserId { get; set; }

    [Column("exception_type")]
    [StringLength(255)]
    public string ExceptionType { get; set; } = null!;

    [Column("exception_message")]
    public string ExceptionMessage { get; set; } = null!;

    [Column("stack_trace")]
    public string? StackTrace { get; set; }

    [Column("request_url")]
    [StringLength(255)]
    public string? RequestUrl { get; set; }

    [Column("http_method")]
    [StringLength(50)]
    public string? HttpMethod { get; set; }

    [Column("user_agent")]
    [StringLength(50)]
    public string? UserAgent { get; set; }

    [Column("ip_address")]
    [StringLength(50)]
    public string? IpAddress { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("ExceptionLogs")]
    public virtual User? User { get; set; }
}
