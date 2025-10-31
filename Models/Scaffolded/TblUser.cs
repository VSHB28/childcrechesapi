using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

public partial class tblUser
{
    [Key]
    public int userId { get; set; }

    public int? patnerId { get; set; }

    public int? roleId { get; set; }

    [StringLength(100)]
    public string? userName { get; set; }

    [StringLength(100)]
    public string? email { get; set; }

    public bool? isEmailVerified { get; set; }

    [StringLength(15)]
    public string? mobileNumber { get; set; }

    public bool? isMobileVerfied { get; set; }

    public int? otpEmail { get; set; }

    public int? otpMobile { get; set; }

    [StringLength(255)]
    public string? passwordHash { get; set; }

    [StringLength(255)]
    public string? salt { get; set; }

    public bool? isActive { get; set; }

    public bool? isOtpUsed { get; set; }

    public bool? isloggedin { get; set; }

    public DateOnly? passwordResetDate { get; set; }

    [Column(TypeName = "timestamp without time zone")]
    public DateTime? lastLogInDate { get; set; }

    public int? numberOflogin { get; set; }

    public int? wrongloginAttempts { get; set; }

    public DateOnly? createdAt { get; set; }

    public int? createdby { get; set; }

    public DateOnly? updatedAt { get; set; }

    public int? updatedBy { get; set; }

    [StringLength(250)]
    public string? refreshtoken { get; set; }

    [Column(TypeName = "timestamp without time zone")]
    public DateTime? tokenexpirydate { get; set; }

    public bool? isrevoked { get; set; }
}
