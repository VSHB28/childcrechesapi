using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ChildApp_BRD.DTOs
{
    /// <summary>
    /// Main DTO for PendingRegistration
    /// </summary>
    public class PendingRegistrationDto
    {
        public int PendingRegistrationId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Salt { get; set; } = string.Empty;
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? PhoneNumber { get; set; }
        public int Otp { get; set; }
        public string OtpExpiresAt { get; set; } = string.Empty;
        public string CreatedAt { get; set; } = string.Empty;
        public bool IsOtpUsed { get; set; }
    }
    /// <summary>
    /// Create DTO for PendingRegistration
    /// </summary>
    public class CreatePendingRegistrationDto
    {
        public string Email { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Salt { get; set; } = string.Empty;
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? PhoneNumber { get; set; }
        [Required]
        public int Otp { get; set; }
        [Required]
        public string OtpExpiresAt { get; set; } = string.Empty;
        [Required]
        public string CreatedAt { get; set; } = string.Empty;
        [Required]
        public bool IsOtpUsed { get; set; }
    }
    /// <summary>
    /// Update DTO for PendingRegistration
    /// </summary>
    public class UpdatePendingRegistrationDto
    {
        public int PendingRegistrationId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Salt { get; set; } = string.Empty;
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? PhoneNumber { get; set; }
        [Required]
        public int Otp { get; set; }
        [Required]
        public string OtpExpiresAt { get; set; } = string.Empty;
        [Required]
        public string CreatedAt { get; set; } = string.Empty;
        [Required]
        public bool IsOtpUsed { get; set; }
    }
}
