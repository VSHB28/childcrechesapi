using System.ComponentModel.DataAnnotations;

namespace ChildApp_BRD.DTOs;

// Step 1: Initial registration with basic info
public class InitialRegistrationDto
{
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Username is required")]
    [MinLength(3, ErrorMessage = "Username must be at least 3 characters")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required")]
    [Phone(ErrorMessage = "Invalid phone number format")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "OTP method is required")]
    [RegularExpression("^(email|sms)$", ErrorMessage = "OTP method must be 'email' or 'sms'")]
    public string OtpMethod { get; set; } = string.Empty; // "email" or "sms"
}

// Step 2: OTP validation
public class ValidateOtpDto
{
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "OTP is required")]
    [StringLength(6, MinimumLength = 4, ErrorMessage = "OTP must be between 4-6 digits")]
    public string Otp { get; set; } = string.Empty;
}

// Step 3: Complete registration with additional details
public class CompleteRegistrationDto
{
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Partner ID is required")]
    public decimal PartnerId { get; set; }

    [Required(ErrorMessage = "Role ID is required")]
    public decimal RoleId { get; set; }
}

// Response DTOs
public class InitialRegistrationResponseDto
{
    public string Message { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string OtpMethod { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}

public class OtpValidationResponseDto
{
    public string Message { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsValidated { get; set; }
}

public class RegistrationStatusDto
{
    public string Email { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public bool IsEmailValidated { get; set; }
    public bool IsMobileValidated { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
}
