using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildApp_BRD.Models;

[Table("users")]
public partial class User
{
    [Key]
    [Column("user_id")]
    public int UserId { get; set; }

    [Column("username")]
    [StringLength(50)]
    public string Username { get; set; } = null!;

    [Column("email")]
    [StringLength(255)]
    public string Email { get; set; } = null!;

    [Column("password_hash")]
    [StringLength(255)]
    public string PasswordHash { get; set; } = null!;

    [Column("salt")]
    [StringLength(255)]
    public string Salt { get; set; } = null!;

    [Column("is_active")]
    public bool IsActive { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    [Column("otp")]
    public int? Otp { get; set; }

    [Column("otpexpiryat", TypeName = "timestamp without time zone")]
    public DateTime? Otpexpiryat { get; set; }

    [Column("isotpused")]
    public bool Isotpused { get; set; }

    [Column("isloggedin")]
    public bool Isloggedin { get; set; }

    [Column("lastloginat", TypeName = "timestamp without time zone")]
    public DateTime? Lastloginat { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<ExceptionLog> ExceptionLogs { get; set; } = new List<ExceptionLog>();

    [InverseProperty("User")]
    public virtual UserDetail? UserDetail { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<UserMenu> UserMenus { get; set; } = new List<UserMenu>();

    [InverseProperty("User")]
    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
