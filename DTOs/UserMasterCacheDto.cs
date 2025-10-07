namespace ChildCreches.DTOs;

public class UserMasterCacheDto
{
    public int UserId { get; set; }
    public string? UserName { get; set; }
    public string? Email { get; set; }
    public string? MobileNumber { get; set; }
    public bool? IsActive { get; set; }
    public int? RoleId { get; set; }
    public string? RoleName { get; set; }
    public int? PatnerId { get; set; }
    public string? PatnerName { get; set; }
}