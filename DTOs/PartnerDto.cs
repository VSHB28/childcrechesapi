using System.ComponentModel.DataAnnotations;

namespace ChildCreches.DTOs;

public class PartnerDto
{
    public int PatnerId { get; set; }
    public string? PatnerCode { get; set; }
    public string? PatnerName { get; set; }
    public int? PatnerType { get; set; }
    public string? Email { get; set; }
    public string? MobileNumber { get; set; }
    public string? IsActive { get; set; }
    public DateOnly? CreatedDate { get; set; }
    public int? CreatedBy { get; set; }
    public DateOnly? LastUpdatedDate { get; set; }
    public int? UpdatedBy { get; set; }
    public int? CentreStatus { get; set; }
}

public class CreatePartnerDto
{
    [Required]
    public string PatnerCode { get; set; } = string.Empty;
    [Required]
    public string PatnerName { get; set; } = string.Empty;
    public int? PatnerType { get; set; }
    [EmailAddress]
    public string? Email { get; set; }
    public string? MobileNumber { get; set; }
    public string? IsActive { get; set; }
    public int? CentreStatus { get; set; }
}

public class UpdatePartnerDto
{
    public string? PatnerCode { get; set; }
    public string? PatnerName { get; set; }
    public int? PatnerType { get; set; }
    [EmailAddress]
    public string? Email { get; set; }
    public string? MobileNumber { get; set; }
    public string? IsActive { get; set; }
    public int? CentreStatus { get; set; }
}

