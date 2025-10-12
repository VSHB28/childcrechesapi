using System.ComponentModel.DataAnnotations;

namespace ChildCreches.DTOs;

public class LoginDto
{
    [Required(ErrorMessage = "Email or Phone Number is required")]
    [StringLength(50, ErrorMessage = "Email or Phone Number cannot exceed 50 characters")]
    public string EmailOrPhone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required")]
    [StringLength(100, ErrorMessage = "Password cannot exceed 100 characters")]
    public string Password { get; set; } = string.Empty;
}

public class LoginResponseDto
{
    public string Token { get; set; } = string.Empty;
}

public class LoginWebResponseDto
{

    public UserDto User { get; set; } = new();
    public List<RoleMenuDto> Menus { get; set; } = new();
}

public class ChangePasswordDto
{
    [Required(ErrorMessage = "Current password is required")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "New password is required")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters long")]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirm password is required")]
    [Compare("NewPassword", ErrorMessage = "Passwords do not match")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
