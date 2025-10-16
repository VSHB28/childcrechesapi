using System;
using System.Collections.Generic;

namespace ChildCreches.Models;

public partial class TblHouseholdRegistration
{
    public int HouseholdId { get; set; }

    public string RespondentName { get; set; } = null!;

    public int RespondentGender { get; set; }

    public int RespondentAge { get; set; }

    public string HouseholdHeadName { get; set; } = null!;

    public string? Phone { get; set; }

    public int? Religion { get; set; }

    public string? OtherReligion { get; set; }

    public int? SocialCategory { get; set; }

    public int? IsPvtg { get; set; }

    public string? PvtgName { get; set; }

    public int? PrimaryOccupation { get; set; }

    public string? Remarks { get; set; }

    public int? IsMigrantWorker { get; set; }

    public int? MigrantWorkersCount { get; set; }

    public int? MigrantMonthsAway { get; set; }

    public int? MigrateEveryYear { get; set; }

    public int? NativeStateId { get; set; }

    public int? NativeDistrictId { get; set; }

    public string? MigratedFromVillage { get; set; }

    public int? ChildrenUnder3 { get; set; }

    public int? Children3to6 { get; set; }

    public int? Children6to18 { get; set; }

    public int? AdultsAbove18 { get; set; }

    public int? PregnantWomen { get; set; }

    public int? StateId { get; set; }

    public int? DistrictId { get; set; }

    public int? BlockId { get; set; }

    public int? GramPanchayat { get; set; }

    public int? Village { get; set; }

    public int? Ward { get; set; }

    public string? Address { get; set; }

    public int? Pincode { get; set; }

    public DateOnly VisitDate { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsDeleted { get; set; }

    public string? Householdguid { get; set; }

    public string? Hhcode { get; set; }

    public virtual LocationBlock? Block { get; set; }

    public virtual LocationDistrict? District { get; set; }

    public virtual LocationGp? GramPanchayatNavigation { get; set; }

    public virtual LocationState? State { get; set; }

    public virtual LocationVillage? VillageNavigation { get; set; }
}
