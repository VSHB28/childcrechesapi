using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ChildApp_BRD.DTOs
{
    /// <summary>
    /// Main DTO for UserDetail
    /// </summary>
    public class UserDetailDto
    {
        public int UserDetailId { get; set; }
        public int UserId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public string DateOfBirth { get; set; } = string.Empty;
        public string? Gender { get; set; }
        public string? ProfilePicture { get; set; }
        public string CreatedAt { get; set; } = string.Empty;
        public string UpdatedAt { get; set; } = string.Empty;
    }
    /// <summary>
    /// Create DTO for UserDetail
    /// </summary>
    public class CreateUserDetailDto
    {
        public int UserId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public string DateOfBirth { get; set; } = string.Empty;
        public string? Gender { get; set; }
        public string? ProfilePicture { get; set; }
        [Required]
        public string CreatedAt { get; set; } = string.Empty;
        public string UpdatedAt { get; set; } = string.Empty;
    }
    /// <summary>
    /// Update DTO for UserDetail
    /// </summary>
    public class UpdateUserDetailDto
    {
        public int UserDetailId { get; set; }
        public int UserId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public string DateOfBirth { get; set; } = string.Empty;
        public string? Gender { get; set; }
        public string? ProfilePicture { get; set; }
        [Required]
        public string CreatedAt { get; set; } = string.Empty;
        public string UpdatedAt { get; set; } = string.Empty;
    }
}
