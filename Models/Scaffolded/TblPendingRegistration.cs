using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

[Table("tblPendingRegistration")]
public partial class tblPendingRegistration
{
    [Key]
    public int pendingRegistrationId { get; set; }

    [StringLength(100)]
    public string userName { get; set; } = null!;

    [StringLength(255)]
    public string email { get; set; } = null!;

    public long? mobileNumber { get; set; }

    [StringLength(255)]
    public string passwordHash { get; set; } = null!;

    [StringLength(255)]
    public string? salt { get; set; }

    public int? otpEmail { get; set; }

    public int? otpMobile { get; set; }

    [Column(TypeName = "timestamp without time zone")]
    public DateTime createdAt { get; set; }
}
