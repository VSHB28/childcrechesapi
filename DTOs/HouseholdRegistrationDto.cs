using System.ComponentModel.DataAnnotations;

namespace ChildCreches.DTOs;

public record HouseholdRegistrationDto
(
    int HouseholdId,
    string RespondentName,
    int RespondentGender,
    int RespondentAge,
    string HouseholdHeadName,
    string? Phone,
    int? Religion,
    string? OtherReligion,
    int? SocialCategory,
    int? IsPvtg,
    string? PvtgName,
    int? PrimaryOccupation,
    string? Remarks,
    int? IsMigrantWorker,
    int? MigrantWorkersCount,
    int? MigrantMonthsAway,
    int? MigrateEveryYear,
    int? NativeStateId,
    int? NativeDistrictId,
    string? MigratedFromVillage,
    int? ChildrenUnder3,
    int? Children3to6,
    int? Children6to18,
    int? AdultsAbove18,
    int? PregnantWomen,
    int? StateId,
    int? DistrictId,
    int? BlockId,
    int? GramPanchayat,
    int? Village,
    int? Ward,
    string? Address,
    int? Pincode,
    DateOnly VisitDate,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    int? CreatedBy,
    int? UpdatedBy,
    bool? IsActive,
    bool? IsDeleted
);

public record CreateHouseholdRegistrationDto
{
    [Required]
    public string RespondentName { get; init; } = string.Empty;

    [Required]
    public int RespondentGender { get; init; }

    [Required]
    public int RespondentAge { get; init; }

    [Required]
    public string HouseholdHeadName { get; init; } = string.Empty;

    public string? Phone { get; init; }

    public int? Religion { get; init; }

    public string? OtherReligion { get; init; }

    public int? SocialCategory { get; init; }

    public int? IsPvtg { get; init; }

    public string? PvtgName { get; init; }

    public int? PrimaryOccupation { get; init; }

    public string? Remarks { get; init; }

    public int? IsMigrantWorker { get; init; }

    public int? MigrantWorkersCount { get; init; }

    public int? MigrantMonthsAway { get; init; }

    public int? MigrateEveryYear { get; init; }

    public int? NativeStateId { get; init; }

    public int? NativeDistrictId { get; init; }

    public string? MigratedFromVillage { get; init; }

    public int? ChildrenUnder3 { get; init; }

    public int? Children3to6 { get; init; }

    public int? Children6to18 { get; init; }

    public int? AdultsAbove18 { get; init; }

    public int? PregnantWomen { get; init; }

    public int? StateId { get; init; }

    public int? DistrictId { get; init; }

    public int? BlockId { get; init; }

    public int? GramPanchayat { get; init; }

    public int? Village { get; init; }

    public int? Ward { get; init; }

    public string? Address { get; init; }

    public int? Pincode { get; init; }

    [Required]
    public DateOnly VisitDate { get; init; }

    public int? CreatedBy { get; init; }
}

public record UpdateHouseholdRegistrationDto
{
    [Required]
    public string RespondentName { get; init; } = string.Empty;

    [Required]
    public int RespondentGender { get; init; }

    [Required]
    public int RespondentAge { get; init; }

    [Required]
    public string HouseholdHeadName { get; init; } = string.Empty;

    public string? Phone { get; init; }

    public int? Religion { get; init; }

    public string? OtherReligion { get; init; }

    public int? SocialCategory { get; init; }

    public int? IsPvtg { get; init; }

    public string? PvtgName { get; init; }

    public int? PrimaryOccupation { get; init; }

    public string? Remarks { get; init; }

    public int? IsMigrantWorker { get; init; }

    public int? MigrantWorkersCount { get; init; }

    public int? MigrantMonthsAway { get; init; }

    public int? MigrateEveryYear { get; init; }

    public int? NativeStateId { get; init; }

    public int? NativeDistrictId { get; init; }

    public string? MigratedFromVillage { get; init; }

    public int? ChildrenUnder3 { get; init; }

    public int? Children3to6 { get; init; }

    public int? Children6to18 { get; init; }

    public int? AdultsAbove18 { get; init; }

    public int? PregnantWomen { get; init; }

    public int? StateId { get; init; }

    public int? DistrictId { get; init; }

    public int? BlockId { get; init; }

    public int? GramPanchayat { get; init; }

    public int? Village { get; init; }

    public int? Ward { get; init; }

    public string? Address { get; init; }

    public int? Pincode { get; init; }

    [Required]
    public DateOnly VisitDate { get; init; }

    public int? UpdatedBy { get; init; }
}

public record HouseholdRegistrationSearchDto
{
    public string? SearchTerm { get; init; }
    public int? StateId { get; init; }
    public int? DistrictId { get; init; }
    public int? BlockId { get; init; }
    public int? Village { get; init; }
    public int? Religion { get; init; }
    public int? SocialCategory { get; init; }
    public int? IsMigrantWorker { get; init; }
    public DateOnly? VisitDateFrom { get; init; }
    public DateOnly? VisitDateTo { get; init; }
    public bool? IsActive { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? SortBy { get; init; } = "HouseholdId";
    public string? SortDirection { get; init; } = "desc";
}
