using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ChildApp_BRD.DTOs
{
    /// <summary>
    /// Main DTO for User
    /// </summary>
    public class UserDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Salt { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string CreatedAt { get; set; } = string.Empty;
        public string UpdatedAt { get; set; } = string.Empty;
        public int? Otp { get; set; }
        public string Otpexpiryat { get; set; } = string.Empty;
        public bool Isotpused { get; set; }
        public bool Isloggedin { get; set; }
        public string Lastloginat { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public UserDetailDto? UserDetail { get; set; }
        public List<int> RoleIds { get; set; } = new List<int>();
    }
    /// <summary>
    /// Create DTO for User
    /// </summary>
    public class CreateUserDto
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Salt { get; set; } = string.Empty;
        [Required]
        public bool IsActive { get; set; }
        [Required]
        public string CreatedAt { get; set; } = string.Empty;
        public string UpdatedAt { get; set; } = string.Empty;
        public int? Otp { get; set; }
        public string Otpexpiryat { get; set; } = string.Empty;
        [Required]
        public bool Isotpused { get; set; }
        [Required]
        public bool Isloggedin { get; set; }
        public string Lastloginat { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public UserDetailDto? UserDetail { get; set; }
        public List<int> RoleIds { get; set; } = new List<int>();
    }
    /// <summary>
    /// Update DTO for User
    /// </summary>
    public class UpdateUserDto
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Salt { get; set; } = string.Empty;
        [Required]
        public bool IsActive { get; set; }
        [Required]
        public string CreatedAt { get; set; } = string.Empty;
        public string UpdatedAt { get; set; } = string.Empty;
        public int? Otp { get; set; }
        public string Otpexpiryat { get; set; } = string.Empty;
        [Required]
        public bool Isotpused { get; set; }
        [Required]
        public bool Isloggedin { get; set; }
        public string Lastloginat { get; set; } = string.Empty;
        public UserDetailDto? UserDetail { get; set; }
        public List<int> RoleIds { get; set; } = new List<int>();
    }
}
