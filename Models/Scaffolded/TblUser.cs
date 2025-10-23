using System;
using System.Collections.Generic;

namespace ChildCreches.Models.Scaffolded;

public partial class TblUser
{
    public int UserId { get; set; }

    public int? PatnerId { get; set; }

    public int? RoleId { get; set; }

    public string? UserName { get; set; }

    public string? Email { get; set; }

    public bool? IsEmailVerified { get; set; }

    public string? MobileNumber { get; set; }

    public bool? IsMobileVerfied { get; set; }

    public int? OtpEmail { get; set; }

    public int? OtpMobile { get; set; }

    public string? PasswordHash { get; set; }

    public string? Salt { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsOtpUsed { get; set; }

    public bool? Isloggedin { get; set; }

    public DateOnly? PasswordResetDate { get; set; }

    public DateTime? LastLogInDate { get; set; }

    public int? NumberOflogin { get; set; }

    public int? WrongloginAttempts { get; set; }

    public DateOnly? CreatedAt { get; set; }

    public int? Createdby { get; set; }

    public DateOnly? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public string? Refreshtoken { get; set; }

    public DateTime? Tokenexpirydate { get; set; }

    public bool? Isrevoked { get; set; }

    public virtual ICollection<TblUsersGeography> TblUsersGeographies { get; set; } = new List<TblUsersGeography>();
}
