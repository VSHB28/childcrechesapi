namespace ChildCreches.DTOs;

public class MstFlagDto
{
    public int Id { get; set; }
    public string FlagName { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
}

public class CreateMstFlagDto
{
    public string FlagName { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}

public class UpdateMstFlagDto
{
    public string? FlagName { get; set; }
    public string? Description { get; set; }
    public bool? IsActive { get; set; }
}

public class MstFlagWithValuesDto
{
    public int Id { get; set; }
    public string FlagName { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
    public List<FlagValueDto> FlagValues { get; set; } = new List<FlagValueDto>();
}

public class CreateMstFlagWithValuesDto
{
    public string FlagName { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public List<CreateFlagValueDto> FlagValues { get; set; } = new List<CreateFlagValueDto>();
}

public class UpdateMstFlagWithValuesDto
{
    public string? FlagName { get; set; }
    public string? Description { get; set; }
    public bool? IsActive { get; set; }
    public List<UpdateFlagValueDto>? FlagValues { get; set; }
}
