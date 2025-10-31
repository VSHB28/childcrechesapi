using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

[Table("childRegistrationAdmission")]
[Index("childId", Name = "AK_childRegistrationAdmission_childId", IsUnique = true)]
[Index("birthDistrictId", Name = "IX_childRegistrationAdmission_birthDistrictId")]
[Index("birthStateId", Name = "IX_childRegistrationAdmission_birthStateId")]
[Index("nativeDistrictId", Name = "IX_childRegistrationAdmission_nativeDistrictId")]
[Index("nativeStateId", Name = "IX_childRegistrationAdmission_nativeStateId")]
[Index("childId", Name = "UQ_childRegistrationAdmission_childId", IsUnique = true)]
public partial class childRegistrationAdmission
{
    [Key]
    public int id { get; set; }

    [StringLength(50)]
    public string childId { get; set; } = null!;

    [StringLength(50)]
    public string? childTrakingID { get; set; }

    [StringLength(50)]
    public string? centreId { get; set; }

    [StringLength(100)]
    public string? respondentName { get; set; }

    public int? respondentRelation { get; set; }

    public DateOnly? admissionDate { get; set; }

    [StringLength(100)]
    public string? childName { get; set; }

    [StringLength(100)]
    public string? fatherName { get; set; }

    [StringLength(100)]
    public string? motherName { get; set; }

    [StringLength(50)]
    public string? childRegisterNo { get; set; }

    public int? childSex { get; set; }

    public DateOnly? childDob { get; set; }

    public int? dobSource { get; set; }

    public bool? vaccinationCard { get; set; }

    [StringLength(255)]
    public string? immunizationsReceived { get; set; }

    public int? birthStateId { get; set; }

    public int? birthDistrictId { get; set; }

    [StringLength(50)]
    public string? childReligion { get; set; }

    public int? ageMonths { get; set; }

    public int? admissionCategory { get; set; }

    public bool? isAnganwadiRegistered { get; set; }

    public bool? hasDisability { get; set; }

    public int? disabilityTypes { get; set; }

    [StringLength(255)]
    public string? hasChronicIllness { get; set; }

    public bool? isChronicIllnessDetails { get; set; }

    [StringLength(255)]
    public string? chronicIllnessDetails { get; set; }

    public int? treatmentLocation { get; set; }

    public bool? isMesurmentTaken { get; set; }

    public int? mesurmentEquipmentId { get; set; }

    public double? heightCm { get; set; }

    public double? weightKg { get; set; }

    [StringLength(100)]
    public string? nutritionCategory { get; set; }

    public int? weightForAgeCat { get; set; }

    public double? weightForAgeZscore { get; set; }

    public int? weightForHeightCat { get; set; }

    public double? weightForHeightZscore { get; set; }

    public int? heightForAgeCat { get; set; }

    public double? heightForAgeZscore { get; set; }

    [StringLength(50)]
    public string? birthOrder { get; set; }

    public int? youngerSiblingAge { get; set; }

    [StringLength(50)]
    public string? youngerSiblingPresent { get; set; }

    [StringLength(255)]
    public string? siblingMortality { get; set; }

    [StringLength(255)]
    public string? earlyFoodGiven { get; set; }

    [StringLength(255)]
    public string? continuedBreastfeeding { get; set; }

    [StringLength(50)]
    public string? firstSolidFoodAge { get; set; }

    [StringLength(255)]
    public string? mealsLast24h { get; set; }

    [StringLength(255)]
    public string? currentDietItems { get; set; }

    [StringLength(255)]
    public string? exclusiveBreastfeeding { get; set; }

    public int? socialGroup { get; set; }

    [StringLength(50)]
    public string? fatherContact { get; set; }

    [StringLength(100)]
    public string? fatherEducation { get; set; }

    [StringLength(100)]
    public string? fatherOccupation { get; set; }

    [StringLength(50)]
    public string? fatherLaborCard { get; set; }

    [StringLength(50)]
    public string? motherContact { get; set; }

    [StringLength(100)]
    public string? motherEducation { get; set; }

    [StringLength(100)]
    public string? motherOccupation { get; set; }

    [StringLength(50)]
    public string? motherLaborCard { get; set; }

    public int? nativeStateId { get; set; }

    public int? nativeDistrictId { get; set; }

    [StringLength(50)]
    public string? homeLanguage { get; set; }

    [StringLength(100)]
    public string? caregiverDuringWork { get; set; }

    [StringLength(100)]
    public string? emergencyContact { get; set; }

    public DateOnly? createdAt { get; set; }

    public int? createdBy { get; set; }

    public DateOnly? lastUpdatedDate { get; set; }

    public int? updatedBy { get; set; }

    [StringLength(20)]
    public string? centreStatus { get; set; }

    public string? household_guid { get; set; }

    public string? child_guid { get; set; }

    [Column(TypeName = "timestamp without time zone")]
    public DateTime? EnrollmentDate { get; set; }

    [Column(TypeName = "timestamp without time zone")]
    public DateTime? mortalitydate { get; set; }

    public bool? ismortality { get; set; }

    [InverseProperty("child")]
    public virtual ICollection<tblChildAttendanceDaily> tblChildAttendanceDailies { get; set; } = new List<tblChildAttendanceDaily>();

    [InverseProperty("child")]
    public virtual ICollection<tblChildAttendanceMonthly> tblChildAttendanceMonthlies { get; set; } = new List<tblChildAttendanceMonthly>();

    [InverseProperty("child")]
    public virtual ICollection<tblChildImmunization> tblChildImmunizations { get; set; } = new List<tblChildImmunization>();

    [InverseProperty("child")]
    public virtual ICollection<tblChildTransfer> tblChildTransfers { get; set; } = new List<tblChildTransfer>();

    [InverseProperty("child")]
    public virtual ICollection<tblGrowthMonitoringDaily> tblGrowthMonitoringDailies { get; set; } = new List<tblGrowthMonitoringDaily>();

    [InverseProperty("child")]
    public virtual ICollection<tblNutritionTrackingDaily> tblNutritionTrackingDailies { get; set; } = new List<tblNutritionTrackingDaily>();

    [InverseProperty("child")]
    public virtual ICollection<tblNutritionTrackingMonthly> tblNutritionTrackingMonthlies { get; set; } = new List<tblNutritionTrackingMonthly>();
}
