namespace ChildCreches.DTOs;

public class UserDto
{
    public int UserId { get; set; }
    public decimal PatnerId { get; set; }
    public decimal RoleId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsEmailVerified { get; set; }
    public string? MobileNumber { get; set; }
    public bool IsMobileVerfied { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ModifiedOn { get; set; }
}

// API Response DTO with 0/1 format for boolean fields
public class UserApiResponseDto
{
    public int UserId { get; set; }
    public decimal PatnerId { get; set; }
    public decimal RoleId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int IsEmailVerified { get; set; }
    public string? MobileNumber { get; set; }
    public int IsMobileVerfied { get; set; }
    public int IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ModifiedOn { get; set; }
}

public class CreateUserDto
{
    public decimal PatnerId { get; set; }
    public decimal RoleId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? MobileNumber { get; set; }
    public string Password { get; set; } = string.Empty;
}

public class UpdateUserDto
{
    public decimal PatnerId { get; set; }
    public decimal RoleId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? MobileNumber { get; set; }
    public bool IsActive { get; set; }
}

public class UserLoginDto
{
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class UserLoginResponseDto
{
    public string Token { get; set; } = string.Empty;
    public UserDto User { get; set; } = new();
    public DateTime ExpiresAt { get; set; }
}
