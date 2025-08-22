using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildApp_BRD.Models;

[Table("students")]
[Index("Email", Name = "students_email_key", IsUnique = true)]
public class Student
{
    [Key]
    [Column("student_id")]
    public int StudentId { get; set; }

    [Column("full_name")]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Column("email")]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Column("phone_number")]
    [StringLength(15)]
    public string PhoneNumber { get; set; } = string.Empty;

    [Column("gender_id")]
    public int GenderId { get; set; }

    [Column("date_of_birth")]
    public DateOnly DateOfBirth { get; set; }

    [Column("course")]
    [StringLength(100)]
    public string Course { get; set; } = string.Empty;

    [ForeignKey("GenderId")]
    [InverseProperty("Students")]
    public virtual Gender Gender { get; set; } = null!;
}
