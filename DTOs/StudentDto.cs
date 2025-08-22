using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ChildApp_BRD.DTOs
{
    /// <summary>
    /// Main DTO for Student
    /// </summary>
    public class StudentDto
    {
        public int StudentId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public int GenderId { get; set; }
        public string DateOfBirth { get; set; } = string.Empty;
        public string Course { get; set; } = string.Empty;
    }
    /// <summary>
    /// Create DTO for Student
    /// </summary>
    public class CreateStudentDto
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public int GenderId { get; set; }
        [Required]
        public string DateOfBirth { get; set; } = string.Empty;
        public string Course { get; set; } = string.Empty;
    }
    /// <summary>
    /// Update DTO for Student
    /// </summary>
    public class UpdateStudentDto
    {
        public int StudentId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public int GenderId { get; set; }
        [Required]
        public string DateOfBirth { get; set; } = string.Empty;
        public string Course { get; set; } = string.Empty;
    }
}
