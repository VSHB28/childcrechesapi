using System;
using System.Collections.Generic;

namespace ChildCreches.Models;

public partial class ChildRegistrationAdmission
{
    public int Id { get; set; }

    public string ChildId { get; set; } = null!;

    public string? ChildTrakingId { get; set; }

    public string? CentreId { get; set; }

    public string? RespondentName { get; set; }

    public int? RespondentRelation { get; set; }

    public DateOnly? AdmissionDate { get; set; }

    public string? ChildName { get; set; }

    public string? FatherName { get; set; }

    public string? MotherName { get; set; }

    public string? ChildRegisterNo { get; set; }

    public int? ChildSex { get; set; }

    public DateOnly? ChildDob { get; set; }

    public int? DobSource { get; set; }

    public bool? VaccinationCard { get; set; }

    public string? ImmunizationsReceived { get; set; }

    public int? BirthStateId { get; set; }

    public int? BirthDistrictId { get; set; }

    public string? ChildReligion { get; set; }

    public int? AgeMonths { get; set; }

    public int? AgeDays { get; set; }

    public int? AgeYears { get; set; }

    public int? AdmissionCategory { get; set; }

    public bool? IsAnganwadiRegistered { get; set; }

    public bool? HasDisability { get; set; }

    public int? DisabilityTypes { get; set; }

    public string? HasChronicIllness { get; set; }

    public bool? IsChronicIllnessDetails { get; set; }

    public string? ChronicIllnessDetails { get; set; }

    public int? TreatmentLocation { get; set; }

    public bool? IsMesurmentTaken { get; set; }

    public int? MesurmentEquipmentId { get; set; }

    public double? HeightCm { get; set; }

    public double? WeightKg { get; set; }

    public string? NutritionCategory { get; set; }

    public int? WeightForAgeCat { get; set; }

    public double? WeightForAgeZscore { get; set; }

    public int? WeightForHeightCat { get; set; }

    public double? WeightForHeightZscore { get; set; }

    public int? HeightForAgeCat { get; set; }

    public double? HeightForAgeZscore { get; set; }

    public string? BirthOrder { get; set; }

    public int? YoungerSiblingAge { get; set; }

    public string? YoungerSiblingPresent { get; set; }

    public string? SiblingMortality { get; set; }

    public string? EarlyFoodGiven { get; set; }

    public string? ContinuedBreastfeeding { get; set; }

    public string? FirstSolidFoodAge { get; set; }

    public string? MealsLast24h { get; set; }

    public string? CurrentDietItems { get; set; }

    public string? ExclusiveBreastfeeding { get; set; }

    public int? SocialGroup { get; set; }

    public string? FatherContact { get; set; }

    public string? FatherEducation { get; set; }

    public string? FatherOccupation { get; set; }

    public string? FatherLaborCard { get; set; }

    public string? MotherContact { get; set; }

    public string? MotherEducation { get; set; }

    public string? MotherOccupation { get; set; }

    public string? MotherLaborCard { get; set; }

    public int? NativeStateId { get; set; }

    public int? NativeDistrictId { get; set; }

    public string? HomeLanguage { get; set; }

    public string? CaregiverDuringWork { get; set; }

    public string? EmergencyContact { get; set; }

    public DateOnly? CreatedAt { get; set; }

    public DateOnly? CreatedDate { get; set; }

    public int? CreatedBy { get; set; }

    public DateOnly? LastUpdatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public string? CentreStatus { get; set; }

    public string? HouseholdGuid { get; set; }

    public string? ChildGuid { get; set; }

    public DateTime? EnrollmentDate { get; set; }

    public DateTime? Mortalitydate { get; set; }

    public bool? Ismortality { get; set; }

    public virtual ICollection<TblChildAttendanceDaily> TblChildAttendanceDailies { get; set; } = new List<TblChildAttendanceDaily>();

    public virtual ICollection<TblChildAttendanceMonthly> TblChildAttendanceMonthlies { get; set; } = new List<TblChildAttendanceMonthly>();

    public virtual ICollection<TblChildImmunization> TblChildImmunizations { get; set; } = new List<TblChildImmunization>();

    public virtual ICollection<TblChildTransfer> TblChildTransfers { get; set; } = new List<TblChildTransfer>();

    public virtual ICollection<TblGrowthMonitoringDaily> TblGrowthMonitoringDailies { get; set; } = new List<TblGrowthMonitoringDaily>();

    public virtual ICollection<TblNutritionTrackingDaily> TblNutritionTrackingDailies { get; set; } = new List<TblNutritionTrackingDaily>();

    public virtual ICollection<TblNutritionTrackingMonthly> TblNutritionTrackingMonthlies { get; set; } = new List<TblNutritionTrackingMonthly>();
}
