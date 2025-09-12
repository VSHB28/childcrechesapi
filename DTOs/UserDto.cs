namespace ChildApp_BRD.DTOs;

public class UserDto
{
    public int UserId { get; set; }
    public decimal PartnerId { get; set; }
    public decimal RoleId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsEmailVerified { get; set; }
    public string? MobileNumber { get; set; }
    public bool IsMobileVerified { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime? ModifiedOn { get; set; }
}

public class CreateUserDto
{
    public decimal PartnerId { get; set; }
    public decimal RoleId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? MobileNumber { get; set; }
    public string Password { get; set; } = string.Empty;
}

public class UpdateUserDto
{
    public decimal PartnerId { get; set; }
    public decimal RoleId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? MobileNumber { get; set; }
    public bool IsActive { get; set; }
}

public class UserLoginDto
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class UserLoginResponseDto
{
    public string Token { get; set; } = string.Empty;
    public UserDto User { get; set; } = new();
    public DateTime ExpiresAt { get; set; }
}
