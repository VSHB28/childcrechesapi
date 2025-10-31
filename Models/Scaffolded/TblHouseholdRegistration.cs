using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

[Table("tblHouseholdRegistration")]
public partial class tblHouseholdRegistration
{
    [Key]
    public int HouseholdId { get; set; }

    [StringLength(100)]
    public string RespondentName { get; set; } = null!;

    public int RespondentGender { get; set; }

    public int RespondentAge { get; set; }

    [StringLength(100)]
    public string HouseholdHeadName { get; set; } = null!;

    [StringLength(12)]
    public string? Phone { get; set; }

    public int? Religion { get; set; }

    [StringLength(100)]
    public string? OtherReligion { get; set; }

    public int? SocialCategory { get; set; }

    public int? IsPvtg { get; set; }

    [StringLength(100)]
    public string? PvtgName { get; set; }

    public int? PrimaryOccupation { get; set; }

    public string? Remarks { get; set; }

    public int? IsMigrantWorker { get; set; }

    public int? MigrantWorkersCount { get; set; }

    public int? MigrantMonthsAway { get; set; }

    public int? MigrateEveryYear { get; set; }

    public int? NativeStateId { get; set; }

    public int? NativeDistrictId { get; set; }

    [StringLength(10)]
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

    [Column(TypeName = "timestamp without time zone")]
    public DateTime? CreatedAt { get; set; }

    [Column(TypeName = "timestamp without time zone")]
    public DateTime? UpdatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsDeleted { get; set; }

    public string? householdguid { get; set; }

    public string? hhcode { get; set; }
}
