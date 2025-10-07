using System;
using System.Collections.Generic;
using ChildCreches.Models;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Data;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<CenterStructure> CenterStructures { get; set; }

    public virtual DbSet<ChildRegistrationAdmission> ChildRegistrationAdmissions { get; set; }

    public virtual DbSet<FlagValue> FlagValues { get; set; }

    public virtual DbSet<FlagValueMl> FlagValueMls { get; set; }

    public virtual DbSet<LocationBlock> LocationBlocks { get; set; }

    public virtual DbSet<LocationBlocksMl> LocationBlocksMls { get; set; }

    public virtual DbSet<LocationDistrict> LocationDistricts { get; set; }

    public virtual DbSet<LocationDistrictsMl> LocationDistrictsMls { get; set; }

    public virtual DbSet<LocationGp> LocationGps { get; set; }

    public virtual DbSet<LocationGpMl> LocationGpMls { get; set; }

    public virtual DbSet<LocationState> LocationStates { get; set; }

    public virtual DbSet<LocationStatesMl> LocationStatesMls { get; set; }

    public virtual DbSet<LocationVillage> LocationVillages { get; set; }

    public virtual DbSet<LocationVillageMl> LocationVillageMls { get; set; }

    public virtual DbSet<MstMenu> MstMenus { get; set; }

    public virtual DbSet<MstRole> MstRoles { get; set; }

    public virtual DbSet<Mstflag> Mstflags { get; set; }

    public virtual DbSet<OtpCache> OtpCaches { get; set; }

    public virtual DbSet<TblChildAttendanceDaily> TblChildAttendanceDailies { get; set; }

    public virtual DbSet<TblChildAttendanceMonthly> TblChildAttendanceMonthlies { get; set; }

    public virtual DbSet<TblChildCategory> TblChildCategories { get; set; }

    public virtual DbSet<TblChildImmunization> TblChildImmunizations { get; set; }

    public virtual DbSet<TblChildTransfer> TblChildTransfers { get; set; }

    public virtual DbSet<TblGrowthMonitoringDaily> TblGrowthMonitoringDailies { get; set; }

    public virtual DbSet<TblImmunizationList> TblImmunizationLists { get; set; }

    public virtual DbSet<TblNutritionTrackingDaily> TblNutritionTrackingDailies { get; set; }

    public virtual DbSet<TblNutritionTrackingMonthly> TblNutritionTrackingMonthlies { get; set; }

    public virtual DbSet<TblPatnerOrganitation> TblPatnerOrganitations { get; set; }

    public virtual DbSet<TblPendingRegistration> TblPendingRegistrations { get; set; }

    public virtual DbSet<TblRoleMenu> TblRoleMenus { get; set; }

    public virtual DbSet<TblUser> TblUsers { get; set; }

    public virtual DbSet<TblUsersGeography> TblUsersGeographies { get; set; }

    public virtual DbSet<Tbllabel> Tbllabels { get; set; }

    public virtual DbSet<TbllabelMaster> TbllabelMasters { get; set; }

    public virtual DbSet<Tblusermastercache> Tblusermastercaches { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("pgagent", "pgagent");

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("AuditLogs_pkey");

            entity.HasIndex(e => e.Action, "IX_AuditLogs_Action");

            entity.HasIndex(e => new { e.UserId, e.CreatedAt }, "IX_AuditLogs_UserId_CreatedAt");

            entity.Property(e => e.Action).HasMaxLength(100);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.IpAddress).HasMaxLength(45);
            entity.Property(e => e.RecordId).HasMaxLength(50);
            entity.Property(e => e.TableName).HasMaxLength(100);
            entity.Property(e => e.UserAgent).HasMaxLength(500);
        });

        modelBuilder.Entity<CenterStructure>(entity =>
        {
            entity.HasKey(e => e.CentreId).HasName("PK__centerSt__0AE73BD87759840F");

            entity.ToTable("centerStructure");

            entity.HasIndex(e => e.BlockId, "IX_centerStructure_blockId");

            entity.HasIndex(e => e.DistrictId, "IX_centerStructure_districtId");

            entity.HasIndex(e => e.GpId, "IX_centerStructure_gpId");

            entity.HasIndex(e => e.PartnerId, "IX_centerStructure_partnerId");

            entity.HasIndex(e => e.StateId, "IX_centerStructure_stateId");

            entity.HasIndex(e => e.VillageId, "IX_centerStructure_villageId");

            entity.Property(e => e.CentreId)
                .ValueGeneratedNever()
                .HasColumnName("centreId");
            entity.Property(e => e.BlockId).HasColumnName("blockId");
            entity.Property(e => e.CenterCapacity).HasColumnName("centerCapacity");
            entity.Property(e => e.CenterModelTypeId).HasColumnName("centerModelTypeId");
            entity.Property(e => e.CenterSetting).HasColumnName("centerSetting");
            entity.Property(e => e.CenterSubSetting).HasColumnName("centerSubSetting");
            entity.Property(e => e.CentreCode)
                .HasMaxLength(50)
                .HasColumnName("centreCode");
            entity.Property(e => e.CentreName)
                .HasMaxLength(100)
                .HasColumnName("centreName");
            entity.Property(e => e.CentreRegionId).HasColumnName("centreRegionId");
            entity.Property(e => e.CentreStatus)
                .HasMaxLength(20)
                .HasColumnName("centreStatus");
            entity.Property(e => e.CreatedBy).HasColumnName("createdBy");
            entity.Property(e => e.CreatedDate).HasColumnName("createdDate");
            entity.Property(e => e.DistrictId).HasColumnName("districtId");
            entity.Property(e => e.GpId).HasColumnName("gpId");
            entity.Property(e => e.LastUpdatedDate).HasColumnName("lastUpdatedDate");
            entity.Property(e => e.PartnerId).HasColumnName("partnerId");
            entity.Property(e => e.StateId).HasColumnName("stateId");
            entity.Property(e => e.UpdatedBy).HasColumnName("updatedBy");
            entity.Property(e => e.VillageId).HasColumnName("villageId");

            entity.HasOne(d => d.Block).WithMany(p => p.CenterStructures)
                .HasForeignKey(d => d.BlockId)
                .HasConstraintName("FK__centerStr__block__6477ECF3");

            entity.HasOne(d => d.District).WithMany(p => p.CenterStructures)
                .HasForeignKey(d => d.DistrictId)
                .HasConstraintName("FK__centerStr__distr__6383C8BA");

            entity.HasOne(d => d.Gp).WithMany(p => p.CenterStructures)
                .HasForeignKey(d => d.GpId)
                .HasConstraintName("FK__centerStru__gpId__656C112C");

            entity.HasOne(d => d.Partner).WithMany(p => p.CenterStructures)
                .HasForeignKey(d => d.PartnerId)
                .HasConstraintName("FK__centerStr__partn__03F0984C");

            entity.HasOne(d => d.State).WithMany(p => p.CenterStructures)
                .HasForeignKey(d => d.StateId)
                .HasConstraintName("FK__centerStr__state__628FA481");

            entity.HasOne(d => d.Village).WithMany(p => p.CenterStructures)
                .HasForeignKey(d => d.VillageId)
                .HasConstraintName("FK__centerStr__villa__66603565");
        });

        modelBuilder.Entity<ChildRegistrationAdmission>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__childReg__3213E83F8AAFAA1F");

            entity.ToTable("childRegistrationAdmission");

            entity.HasIndex(e => e.ChildId, "AK_childRegistrationAdmission_childId").IsUnique();

            entity.HasIndex(e => e.BirthDistrictId, "IX_childRegistrationAdmission_birthDistrictId");

            entity.HasIndex(e => e.BirthStateId, "IX_childRegistrationAdmission_birthStateId");

            entity.HasIndex(e => e.NativeDistrictId, "IX_childRegistrationAdmission_nativeDistrictId");

            entity.HasIndex(e => e.NativeStateId, "IX_childRegistrationAdmission_nativeStateId");

            entity.HasIndex(e => e.ChildId, "UQ_childRegistrationAdmission_childId").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.AdmissionCategory).HasColumnName("admissionCategory");
            entity.Property(e => e.AdmissionDate).HasColumnName("admissionDate");
            entity.Property(e => e.AgeDays).HasColumnName("ageDays");
            entity.Property(e => e.AgeMonths).HasColumnName("ageMonths");
            entity.Property(e => e.AgeYears).HasColumnName("ageYears");
            entity.Property(e => e.BirthDistrictId).HasColumnName("birthDistrictId");
            entity.Property(e => e.BirthOrder)
                .HasMaxLength(50)
                .HasColumnName("birthOrder");
            entity.Property(e => e.BirthStateId).HasColumnName("birthStateId");
            entity.Property(e => e.CaregiverDuringWork)
                .HasMaxLength(100)
                .HasColumnName("caregiverDuringWork");
            entity.Property(e => e.CentreId)
                .HasMaxLength(50)
                .HasColumnName("centreId");
            entity.Property(e => e.CentreStatus)
                .HasMaxLength(20)
                .HasColumnName("centreStatus");
            entity.Property(e => e.ChildDob).HasColumnName("childDob");
            entity.Property(e => e.ChildId)
                .HasMaxLength(50)
                .HasColumnName("childId");
            entity.Property(e => e.ChildName)
                .HasMaxLength(100)
                .HasColumnName("childName");
            entity.Property(e => e.ChildRegisterNo)
                .HasMaxLength(50)
                .HasColumnName("childRegisterNo");
            entity.Property(e => e.ChildReligion)
                .HasMaxLength(50)
                .HasColumnName("childReligion");
            entity.Property(e => e.ChildSex).HasColumnName("childSex");
            entity.Property(e => e.ChildTrakingId)
                .HasMaxLength(50)
                .HasColumnName("childTrakingID");
            entity.Property(e => e.ChronicIllnessDetails)
                .HasMaxLength(255)
                .HasColumnName("chronicIllnessDetails");
            entity.Property(e => e.ContinuedBreastfeeding)
                .HasMaxLength(255)
                .HasColumnName("continuedBreastfeeding");
            entity.Property(e => e.CreatedBy).HasColumnName("createdBy");
            entity.Property(e => e.CreatedDate).HasColumnName("createdDate");
            entity.Property(e => e.CurrentDietItems)
                .HasMaxLength(255)
                .HasColumnName("currentDietItems");
            entity.Property(e => e.DisabilityTypes).HasColumnName("disabilityTypes");
            entity.Property(e => e.DobSource).HasColumnName("dobSource");
            entity.Property(e => e.EarlyFoodGiven)
                .HasMaxLength(255)
                .HasColumnName("earlyFoodGiven");
            entity.Property(e => e.EmergencyContact)
                .HasMaxLength(100)
                .HasColumnName("emergencyContact");
            entity.Property(e => e.ExclusiveBreastfeeding)
                .HasMaxLength(255)
                .HasColumnName("exclusiveBreastfeeding");
            entity.Property(e => e.FatherContact)
                .HasMaxLength(50)
                .HasColumnName("fatherContact");
            entity.Property(e => e.FatherEducation)
                .HasMaxLength(100)
                .HasColumnName("fatherEducation");
            entity.Property(e => e.FatherLaborCard)
                .HasMaxLength(50)
                .HasColumnName("fatherLaborCard");
            entity.Property(e => e.FatherName)
                .HasMaxLength(100)
                .HasColumnName("fatherName");
            entity.Property(e => e.FatherOccupation)
                .HasMaxLength(100)
                .HasColumnName("fatherOccupation");
            entity.Property(e => e.FirstSolidFoodAge)
                .HasMaxLength(50)
                .HasColumnName("firstSolidFoodAge");
            entity.Property(e => e.HasChronicIllness)
                .HasMaxLength(255)
                .HasColumnName("hasChronicIllness");
            entity.Property(e => e.HasDisability).HasColumnName("hasDisability");
            entity.Property(e => e.HeightCm).HasColumnName("heightCm");
            entity.Property(e => e.HeightForAgeCat).HasColumnName("heightForAgeCat");
            entity.Property(e => e.HeightForAgeZscore).HasColumnName("heightForAgeZscore");
            entity.Property(e => e.HomeLanguage)
                .HasMaxLength(50)
                .HasColumnName("homeLanguage");
            entity.Property(e => e.ImmunizationsReceived)
                .HasMaxLength(255)
                .HasColumnName("immunizationsReceived");
            entity.Property(e => e.IsAnganwadiRegistered).HasColumnName("isAnganwadiRegistered");
            entity.Property(e => e.IsChronicIllnessDetails).HasColumnName("isChronicIllnessDetails");
            entity.Property(e => e.IsMesurmentTaken).HasColumnName("isMesurmentTaken");
            entity.Property(e => e.LastUpdatedDate).HasColumnName("lastUpdatedDate");
            entity.Property(e => e.MealsLast24h)
                .HasMaxLength(255)
                .HasColumnName("mealsLast24h");
            entity.Property(e => e.MesurmentEquipmentId).HasColumnName("mesurmentEquipmentId");
            entity.Property(e => e.MotherContact)
                .HasMaxLength(50)
                .HasColumnName("motherContact");
            entity.Property(e => e.MotherEducation)
                .HasMaxLength(100)
                .HasColumnName("motherEducation");
            entity.Property(e => e.MotherLaborCard)
                .HasMaxLength(50)
                .HasColumnName("motherLaborCard");
            entity.Property(e => e.MotherName)
                .HasMaxLength(100)
                .HasColumnName("motherName");
            entity.Property(e => e.MotherOccupation)
                .HasMaxLength(100)
                .HasColumnName("motherOccupation");
            entity.Property(e => e.NativeDistrictId).HasColumnName("nativeDistrictId");
            entity.Property(e => e.NativeStateId).HasColumnName("nativeStateId");
            entity.Property(e => e.NutritionCategory)
                .HasMaxLength(100)
                .HasColumnName("nutritionCategory");
            entity.Property(e => e.RespondentName)
                .HasMaxLength(100)
                .HasColumnName("respondentName");
            entity.Property(e => e.RespondentRelation).HasColumnName("respondentRelation");
            entity.Property(e => e.SiblingMortality)
                .HasMaxLength(255)
                .HasColumnName("siblingMortality");
            entity.Property(e => e.SocialGroup).HasColumnName("socialGroup");
            entity.Property(e => e.TreatmentLocation).HasColumnName("treatmentLocation");
            entity.Property(e => e.UpdatedBy).HasColumnName("updatedBy");
            entity.Property(e => e.VaccinationCard).HasColumnName("vaccinationCard");
            entity.Property(e => e.WeightForAgeCat).HasColumnName("weightForAgeCat");
            entity.Property(e => e.WeightForAgeZscore).HasColumnName("weightForAgeZscore");
            entity.Property(e => e.WeightForHeightCat).HasColumnName("weightForHeightCat");
            entity.Property(e => e.WeightForHeightZscore).HasColumnName("weightForHeightZscore");
            entity.Property(e => e.WeightKg).HasColumnName("weightKg");
            entity.Property(e => e.YoungerSiblingAge).HasColumnName("youngerSiblingAge");
            entity.Property(e => e.YoungerSiblingPresent)
                .HasMaxLength(50)
                .HasColumnName("youngerSiblingPresent");

            entity.HasOne(d => d.BirthDistrict).WithMany(p => p.ChildRegistrationAdmissionBirthDistricts)
                .HasForeignKey(d => d.BirthDistrictId)
                .HasConstraintName("FK__childRegi__birth__4E1E9780");

            entity.HasOne(d => d.BirthState).WithMany(p => p.ChildRegistrationAdmissionBirthStates)
                .HasForeignKey(d => d.BirthStateId)
                .HasConstraintName("FK__childRegi__birth__4D2A7347");

            entity.HasOne(d => d.NativeDistrict).WithMany(p => p.ChildRegistrationAdmissionNativeDistricts)
                .HasForeignKey(d => d.NativeDistrictId)
                .HasConstraintName("FK__childRegi__nativ__5006DFF2");

            entity.HasOne(d => d.NativeState).WithMany(p => p.ChildRegistrationAdmissionNativeStates)
                .HasForeignKey(d => d.NativeStateId)
                .HasConstraintName("FK__childRegi__nativ__4F12BBB9");
        });

        modelBuilder.Entity<FlagValue>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("FlagValues_pkey");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            entity.Property(e => e.UpdatedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);
            entity.Property(e => e.Value).HasMaxLength(500);

            entity.HasOne(d => d.FlagCodeNavigation).WithMany(p => p.FlagValues)
                .HasForeignKey(d => d.FlagCode)
                .HasConstraintName("FK_FlagValues_mstflag");
        });

        modelBuilder.Entity<FlagValueMl>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("FlagValueMl_pkey");

            entity.ToTable("FlagValueMl");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.TranslatedValue).HasMaxLength(500);
            entity.Property(e => e.UpdatedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);

            entity.HasOne(d => d.FlagValue).WithMany(p => p.FlagValueMls)
                .HasForeignKey(d => d.FlagValueId)
                .HasConstraintName("FK_FlagValueMl_FlagValues");
        });

        modelBuilder.Entity<LocationBlock>(entity =>
        {
            entity.HasKey(e => e.BlockId).HasName("PK__location__17B8445ADCA53FFC");

            entity.ToTable("locationBlocks");

            entity.HasIndex(e => e.DistrictId, "IX_locationBlocks_districtId");

            entity.Property(e => e.BlockId)
                .ValueGeneratedNever()
                .HasColumnName("blockId");
            entity.Property(e => e.BlockCode)
                .HasMaxLength(50)
                .HasColumnName("blockCode");
            entity.Property(e => e.BlockName)
                .HasMaxLength(50)
                .HasColumnName("blockName");
            entity.Property(e => e.DistrictId).HasColumnName("districtId");
            entity.Property(e => e.IsActive).HasColumnName("isActive");

            entity.HasOne(d => d.District).WithMany(p => p.LocationBlocks)
                .HasForeignKey(d => d.DistrictId)
                .HasConstraintName("FK__locationB__distr__3B75D760");
        });

        modelBuilder.Entity<LocationBlocksMl>(entity =>
        {
            entity.HasKey(e => e.Blocktranslationid).HasName("PK__location__BC9FB7D2E1FB2807");

            entity.ToTable("locationBlocks_ML");

            entity.HasIndex(e => e.BlockId, "IX_locationBlocks_ML_blockId");

            entity.HasIndex(e => e.DistrictId, "IX_locationBlocks_ML_districtId");

            entity.Property(e => e.Blocktranslationid)
                .ValueGeneratedNever()
                .HasColumnName("blocktranslationid");
            entity.Property(e => e.BlockId).HasColumnName("blockId");
            entity.Property(e => e.BlockName)
                .HasMaxLength(50)
                .HasColumnName("blockName");
            entity.Property(e => e.DistrictId).HasColumnName("districtId");
            entity.Property(e => e.Languagecode).HasColumnName("languagecode");

            entity.HasOne(d => d.Block).WithMany(p => p.LocationBlocksMls)
                .HasForeignKey(d => d.BlockId)
                .HasConstraintName("FK__locationB__block__4AB81AF0");

            entity.HasOne(d => d.District).WithMany(p => p.LocationBlocksMls)
                .HasForeignKey(d => d.DistrictId)
                .HasConstraintName("FK__locationB__distr__4BAC3F29");
        });

        modelBuilder.Entity<LocationDistrict>(entity =>
        {
            entity.HasKey(e => e.DistrictId).HasName("PK__location__2BAEF7102781BC57");

            entity.ToTable("locationDistricts");

            entity.HasIndex(e => e.StateId, "IX_locationDistricts_stateId");

            entity.Property(e => e.DistrictId).HasColumnName("districtId");
            entity.Property(e => e.DistrictCode)
                .HasMaxLength(50)
                .HasColumnName("districtCode");
            entity.Property(e => e.DistrictName)
                .HasMaxLength(50)
                .HasColumnName("districtName");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.StateId).HasColumnName("stateId");

            entity.HasOne(d => d.State).WithMany(p => p.LocationDistricts)
                .HasForeignKey(d => d.StateId)
                .HasConstraintName("FK__locationD__state__38996AB5");
        });

        modelBuilder.Entity<LocationDistrictsMl>(entity =>
        {
            entity.HasKey(e => e.Districttranslationid).HasName("PK__location__6B00D94147BFD6D0");

            entity.ToTable("locationDistricts_ML");

            entity.HasIndex(e => e.DistrictId, "IX_locationDistricts_ML_districtId");

            entity.HasIndex(e => e.StateId, "IX_locationDistricts_ML_stateId");

            entity.Property(e => e.Districttranslationid)
                .ValueGeneratedNever()
                .HasColumnName("districttranslationid");
            entity.Property(e => e.DistrictId).HasColumnName("districtId");
            entity.Property(e => e.DistrictName)
                .HasMaxLength(50)
                .HasColumnName("districtName");
            entity.Property(e => e.Languagecode).HasColumnName("languagecode");
            entity.Property(e => e.StateId).HasColumnName("stateId");

            entity.HasOne(d => d.District).WithMany(p => p.LocationDistrictsMls)
                .HasForeignKey(d => d.DistrictId)
                .HasConstraintName("FK__locationD__distr__46E78A0C");

            entity.HasOne(d => d.State).WithMany(p => p.LocationDistrictsMls)
                .HasForeignKey(d => d.StateId)
                .HasConstraintName("FK__locationD__state__47DBAE45");
        });

        modelBuilder.Entity<LocationGp>(entity =>
        {
            entity.HasKey(e => e.GpId).HasName("PK__location__45BD6F7C3FA1BFAF");

            entity.ToTable("locationGP");

            entity.HasIndex(e => e.BlockId, "IX_locationGP_blockId");

            entity.Property(e => e.GpId)
                .ValueGeneratedNever()
                .HasColumnName("gpId");
            entity.Property(e => e.BlockId).HasColumnName("blockId");
            entity.Property(e => e.GpCode)
                .HasMaxLength(50)
                .HasColumnName("gpCode");
            entity.Property(e => e.GpName)
                .HasMaxLength(50)
                .HasColumnName("gpName");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.PinCode)
                .HasMaxLength(50)
                .HasColumnName("pinCode");

            entity.HasOne(d => d.Block).WithMany(p => p.LocationGps)
                .HasForeignKey(d => d.BlockId)
                .HasConstraintName("FK__locationG__block__3E52440B");
        });

        modelBuilder.Entity<LocationGpMl>(entity =>
        {
            entity.HasKey(e => e.Gptranslationid);

            entity.ToTable("locationGP_ML");

            entity.HasIndex(e => e.BlockId, "IX_locationGP_ML_blockId");

            entity.HasIndex(e => e.GpId, "IX_locationGP_ML_gpId");

            entity.Property(e => e.Gptranslationid)
                .ValueGeneratedNever()
                .HasColumnName("gptranslationid");
            entity.Property(e => e.BlockId).HasColumnName("blockId");
            entity.Property(e => e.GpId).HasColumnName("gpId");
            entity.Property(e => e.GpName)
                .HasMaxLength(50)
                .HasColumnName("gpName");
            entity.Property(e => e.Languagecode).HasColumnName("languagecode");

            entity.HasOne(d => d.Block).WithMany(p => p.LocationGpMls)
                .HasForeignKey(d => d.BlockId)
                .HasConstraintName("FK_locationGP_ML_locationBlocks");

            entity.HasOne(d => d.Gp).WithMany(p => p.LocationGpMls)
                .HasForeignKey(d => d.GpId)
                .HasConstraintName("FK_locationGP_ML_locationGP");
        });

        modelBuilder.Entity<LocationState>(entity =>
        {
            entity.HasKey(e => e.StateId).HasName("PK__location__A667B9E173E60670");

            entity.ToTable("locationStates");

            entity.Property(e => e.StateId).HasColumnName("stateId");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.StateCode)
                .HasMaxLength(50)
                .HasColumnName("stateCode");
            entity.Property(e => e.StateName)
                .HasMaxLength(50)
                .HasColumnName("stateName");
        });

        modelBuilder.Entity<LocationStatesMl>(entity =>
        {
            entity.HasKey(e => e.Statetranslationid).HasName("PK__location__6266204CC828DE42");

            entity.ToTable("locationStates_ML");

            entity.HasIndex(e => e.Stateid, "IX_locationStates_ML_stateid");

            entity.Property(e => e.Statetranslationid)
                .ValueGeneratedNever()
                .HasColumnName("statetranslationid");
            entity.Property(e => e.Languagecode).HasColumnName("languagecode");
            entity.Property(e => e.StateName)
                .HasMaxLength(50)
                .HasColumnName("stateName");
            entity.Property(e => e.Stateid).HasColumnName("stateid");

            entity.HasOne(d => d.State).WithMany(p => p.LocationStatesMls)
                .HasForeignKey(d => d.Stateid)
                .HasConstraintName("FK__locationS__state__440B1D61");
        });

        modelBuilder.Entity<LocationVillage>(entity =>
        {
            entity.HasKey(e => e.VillageId).HasName("PK__location__C53B3E88F424F372");

            entity.ToTable("locationVillage");

            entity.HasIndex(e => e.GpId, "IX_locationVillage_gpId");

            entity.Property(e => e.VillageId)
                .ValueGeneratedNever()
                .HasColumnName("villageId");
            entity.Property(e => e.GpId).HasColumnName("gpId");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.PinCode)
                .HasMaxLength(50)
                .HasColumnName("pinCode");
            entity.Property(e => e.VillageCode)
                .HasMaxLength(50)
                .HasColumnName("villageCode");
            entity.Property(e => e.VillageName)
                .HasMaxLength(50)
                .HasColumnName("villageName");

            entity.HasOne(d => d.Gp).WithMany(p => p.LocationVillages)
                .HasForeignKey(d => d.GpId)
                .HasConstraintName("FK__locationVi__gpId__412EB0B6");
        });

        modelBuilder.Entity<LocationVillageMl>(entity =>
        {
            entity.HasKey(e => e.Villagetranslationid);

            entity.ToTable("locationVillage_ML");

            entity.HasIndex(e => e.BlockId, "IX_locationVillage_ML_blockId");

            entity.HasIndex(e => e.GpId, "IX_locationVillage_ML_gpId");

            entity.HasIndex(e => e.VillageId, "IX_locationVillage_ML_villageId");

            entity.Property(e => e.Villagetranslationid)
                .ValueGeneratedNever()
                .HasColumnName("villagetranslationid");
            entity.Property(e => e.BlockId).HasColumnName("blockId");
            entity.Property(e => e.GpId).HasColumnName("gpId");
            entity.Property(e => e.Languagecode).HasColumnName("languagecode");
            entity.Property(e => e.VillageId).HasColumnName("villageId");
            entity.Property(e => e.VillageName)
                .HasMaxLength(50)
                .HasColumnName("villageName");

            entity.HasOne(d => d.Block).WithMany(p => p.LocationVillageMls)
                .HasForeignKey(d => d.BlockId)
                .HasConstraintName("FK_locationVillage_ML_locationBlocks");

            entity.HasOne(d => d.Gp).WithMany(p => p.LocationVillageMls)
                .HasForeignKey(d => d.GpId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_locationVillage_ML_locationGP");

            entity.HasOne(d => d.Village).WithMany(p => p.LocationVillageMls)
                .HasForeignKey(d => d.VillageId)
                .HasConstraintName("FK_locationVillage_ML_locationVillage");
        });

        modelBuilder.Entity<MstMenu>(entity =>
        {
            entity.HasKey(e => e.MenuId).HasName("PK__mstMenus__4CA0FADCAB915AAF");

            entity.ToTable("mstMenus");

            entity.Property(e => e.MenuId).HasColumnName("menu_id");
            entity.Property(e => e.CreatedAt).HasColumnName("createdAt");
            entity.Property(e => e.Createdby)
                .HasPrecision(18)
                .HasColumnName("createdby");
            entity.Property(e => e.DisplayOrder).HasColumnName("display_order");
            entity.Property(e => e.IsActive).HasColumnName("is_active");
            entity.Property(e => e.MenuIcon)
                .HasMaxLength(100)
                .HasColumnName("menu_icon");
            entity.Property(e => e.MenuName)
                .HasMaxLength(100)
                .HasColumnName("menu_name");
            entity.Property(e => e.MenuUrl)
                .HasMaxLength(255)
                .HasColumnName("menu_url");
            entity.Property(e => e.ParentMenuId).HasColumnName("parent_menu_id");
            entity.Property(e => e.UpdatedAt).HasColumnName("updatedAt");
            entity.Property(e => e.UpdatedBy)
                .HasPrecision(18)
                .HasColumnName("updatedBy");
        });

        modelBuilder.Entity<MstRole>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__mstRoles__CD98462AAF038023");

            entity.ToTable("mstRoles");

            entity.Property(e => e.RoleId).HasColumnName("roleId");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.RoleName)
                .HasMaxLength(50)
                .HasColumnName("roleName");
        });

        modelBuilder.Entity<Mstflag>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("mstflag_pkey");

            entity.ToTable("mstflag");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.FlagName).HasMaxLength(200);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.UpdatedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        });

        modelBuilder.Entity<OtpCache>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("OtpCaches_pkey");

            entity.HasIndex(e => new { e.EmailOrPhone, e.Purpose, e.ExpiresAt }, "IX_OtpCaches_EmailOrPhone_Purpose_ExpiresAt");

            entity.Property(e => e.Code).HasMaxLength(10);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.EmailOrPhone).HasMaxLength(255);
            entity.Property(e => e.ExpiresAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.IsUsed).HasDefaultValue(false);
            entity.Property(e => e.Purpose).HasMaxLength(50);
        });

        modelBuilder.Entity<TblChildAttendanceDaily>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblChild__3213E83F303C4C3A");

            entity.ToTable("tblChildAttendanceDaily");

            entity.HasIndex(e => e.CentreId, "IX_tblChildAttendanceDaily_centreId");

            entity.HasIndex(e => e.ChildId, "IX_tblChildAttendanceDaily_childId");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.AbsenceRemarks)
                .HasMaxLength(255)
                .HasColumnName("absenceRemarks");
            entity.Property(e => e.AfternoonAttendance).HasColumnName("afternoonAttendance");
            entity.Property(e => e.AttendanceDate).HasColumnName("attendanceDate");
            entity.Property(e => e.AttendanceStatus)
                .HasMaxLength(50)
                .HasColumnName("attendanceStatus");
            entity.Property(e => e.CentreId).HasColumnName("centreId");
            entity.Property(e => e.CentreName)
                .HasMaxLength(100)
                .HasColumnName("centreName");
            entity.Property(e => e.CentreStatus)
                .HasMaxLength(20)
                .HasColumnName("centreStatus");
            entity.Property(e => e.ChildId)
                .HasMaxLength(50)
                .HasColumnName("childId");
            entity.Property(e => e.CreatedBy).HasColumnName("createdBy");
            entity.Property(e => e.CreatedDate).HasColumnName("createdDate");
            entity.Property(e => e.LastUpdatedDate).HasColumnName("lastUpdatedDate");
            entity.Property(e => e.MarkedBy)
                .HasMaxLength(100)
                .HasColumnName("markedBy");
            entity.Property(e => e.MorningAttendance).HasColumnName("morningAttendance");
            entity.Property(e => e.ReasonForAbsence)
                .HasMaxLength(255)
                .HasColumnName("reasonForAbsence");
            entity.Property(e => e.SubReasonForAbsence)
                .HasMaxLength(255)
                .HasColumnName("subReasonForAbsence");
            entity.Property(e => e.UpdatedBy).HasColumnName("updatedBy");
            entity.Property(e => e.VerifiedBy)
                .HasMaxLength(100)
                .HasColumnName("verifiedBy");

            entity.HasOne(d => d.Centre).WithMany(p => p.TblChildAttendanceDailies)
                .HasForeignKey(d => d.CentreId)
                .HasConstraintName("FK__tblChildA__centr__30C33EC3");

            entity.HasOne(d => d.Child).WithMany(p => p.TblChildAttendanceDailies)
                .HasPrincipalKey(p => p.ChildId)
                .HasForeignKey(d => d.ChildId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__tblChildA__child__1F98B2C1");
        });

        modelBuilder.Entity<TblChildAttendanceMonthly>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblChild__3213E83F826A7815");

            entity.ToTable("tblChildAttendanceMonthly");

            entity.HasIndex(e => e.ChildId, "IX_tblChildAttendanceMonthly_childId");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.AttendanceJson)
                .HasMaxLength(1000)
                .HasColumnName("attendanceJSON");
            entity.Property(e => e.AttendanceS)
                .HasMaxLength(255)
                .HasColumnName("attendanceS");
            entity.Property(e => e.CentreStatus)
                .HasMaxLength(20)
                .HasColumnName("centreStatus");
            entity.Property(e => e.ChildId)
                .HasMaxLength(50)
                .HasColumnName("childId");
            entity.Property(e => e.CreatedBy).HasColumnName("createdBy");
            entity.Property(e => e.CreatedDate).HasColumnName("createdDate");
            entity.Property(e => e.LastUpdatedDate).HasColumnName("lastUpdatedDate");
            entity.Property(e => e.MonthId).HasColumnName("monthId");
            entity.Property(e => e.UpdatedBy).HasColumnName("updatedBy");
            entity.Property(e => e.YearId).HasColumnName("yearId");

            entity.HasOne(d => d.Child).WithMany(p => p.TblChildAttendanceMonthlies)
                .HasPrincipalKey(p => p.ChildId)
                .HasForeignKey(d => d.ChildId)
                .HasConstraintName("FK__tblChildA__child__42E1EEFE");
        });

        modelBuilder.Entity<TblChildCategory>(entity =>
        {
            entity.HasKey(e => e.CategoriesId).HasName("PK__tblChild__52A9713880C2483E");

            entity.ToTable("tblChildCategories");

            entity.Property(e => e.CategoriesId)
                .ValueGeneratedNever()
                .HasColumnName("categoriesId");
            entity.Property(e => e.AgeFrom).HasColumnName("ageFrom");
            entity.Property(e => e.AgeTo).HasColumnName("ageTo");
            entity.Property(e => e.Categories).HasColumnName("categories");
            entity.Property(e => e.Description).HasColumnName("description");
        });

        modelBuilder.Entity<TblChildImmunization>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblChild__3213E83F938C8F73");

            entity.ToTable("tblChildImmunization");

            entity.HasIndex(e => e.ChildId, "IX_tblChildImmunization_childId");

            entity.HasIndex(e => e.VaccinationId, "IX_tblChildImmunization_vaccinationId");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Catageory).HasColumnName("catageory");
            entity.Property(e => e.CentreStatus)
                .HasMaxLength(20)
                .HasColumnName("centreStatus");
            entity.Property(e => e.ChildId)
                .HasMaxLength(50)
                .HasColumnName("childId");
            entity.Property(e => e.CreatedBy).HasColumnName("createdBy");
            entity.Property(e => e.CreatedDate).HasColumnName("createdDate");
            entity.Property(e => e.LastUpdatedDate).HasColumnName("lastUpdatedDate");
            entity.Property(e => e.Source).HasColumnName("source");
            entity.Property(e => e.UpdatedBy).HasColumnName("updatedBy");
            entity.Property(e => e.VaccinationDate).HasColumnName("vaccinationDate");
            entity.Property(e => e.VaccinationGiven).HasColumnName("vaccinationGiven");
            entity.Property(e => e.VaccinationId).HasColumnName("vaccinationId");

            entity.HasOne(d => d.Child).WithMany(p => p.TblChildImmunizations)
                .HasPrincipalKey(p => p.ChildId)
                .HasForeignKey(d => d.ChildId)
                .HasConstraintName("FK__tblChildI__child__7FEAFD3E");

            entity.HasOne(d => d.Vaccination).WithMany(p => p.TblChildImmunizations)
                .HasForeignKey(d => d.VaccinationId)
                .HasConstraintName("FK__tblChildI__vacci__00DF2177");
        });

        modelBuilder.Entity<TblChildTransfer>(entity =>
        {
            entity.HasKey(e => e.ChildTrackingId).HasName("PK__tblChild__37161B471DA4EA08");

            entity.ToTable("tblChildTransfer");

            entity.HasIndex(e => e.ChildId, "IX_tblChildTransfer_childId");

            entity.HasIndex(e => e.CurrentCategory, "IX_tblChildTransfer_currentCategory");

            entity.HasIndex(e => e.CurrentCenterId, "IX_tblChildTransfer_currentCenterId");

            entity.HasIndex(e => e.NewCategory, "IX_tblChildTransfer_newCategory");

            entity.HasIndex(e => e.NewCenterId, "IX_tblChildTransfer_newCenterId");

            entity.Property(e => e.ChildTrackingId)
                .ValueGeneratedNever()
                .HasColumnName("childTrackingId");
            entity.Property(e => e.CentreStatus)
                .HasMaxLength(20)
                .HasColumnName("centreStatus");
            entity.Property(e => e.ChildId)
                .HasMaxLength(50)
                .HasColumnName("childId");
            entity.Property(e => e.ChildTrakingId)
                .HasMaxLength(50)
                .HasColumnName("childTrakingID");
            entity.Property(e => e.CreatedBy).HasColumnName("createdBy");
            entity.Property(e => e.CreatedDate).HasColumnName("createdDate");
            entity.Property(e => e.CurrentCategory).HasColumnName("currentCategory");
            entity.Property(e => e.CurrentCenterId).HasColumnName("currentCenterId");
            entity.Property(e => e.LastUpdatedDate).HasColumnName("lastUpdatedDate");
            entity.Property(e => e.NewCategory).HasColumnName("newCategory");
            entity.Property(e => e.NewCenterId).HasColumnName("newCenterId");
            entity.Property(e => e.TransferDate).HasColumnName("transferDate");
            entity.Property(e => e.UpdatedBy).HasColumnName("updatedBy");

            entity.HasOne(d => d.Child).WithMany(p => p.TblChildTransfers)
                .HasPrincipalKey(p => p.ChildId)
                .HasForeignKey(d => d.ChildId)
                .HasConstraintName("FK__tblChildT__child__1AD3FDA4");

            entity.HasOne(d => d.CurrentCategoryNavigation).WithMany(p => p.TblChildTransferCurrentCategoryNavigations)
                .HasForeignKey(d => d.CurrentCategory)
                .HasConstraintName("FK__tblChildT__curre__1DB06A4F");

            entity.HasOne(d => d.CurrentCenter).WithMany(p => p.TblChildTransferCurrentCenters)
                .HasForeignKey(d => d.CurrentCenterId)
                .HasConstraintName("FK__tblChildT__curre__1BC821DD");

            entity.HasOne(d => d.NewCategoryNavigation).WithMany(p => p.TblChildTransferNewCategoryNavigations)
                .HasForeignKey(d => d.NewCategory)
                .HasConstraintName("FK__tblChildT__newCa__1EA48E88");

            entity.HasOne(d => d.NewCenter).WithMany(p => p.TblChildTransferNewCenters)
                .HasForeignKey(d => d.NewCenterId)
                .HasConstraintName("FK__tblChildT__newCe__1CBC4616");
        });

        modelBuilder.Entity<TblGrowthMonitoringDaily>(entity =>
        {
            entity.HasKey(e => e.MonitoringId).HasName("PK__tblGrowt__8EFD2BE2477A9A22");

            entity.ToTable("tblGrowthMonitoringDaily");

            entity.HasIndex(e => e.ChildId, "IX_tblGrowthMonitoringDaily_childId");

            entity.Property(e => e.MonitoringId)
                .ValueGeneratedNever()
                .HasColumnName("monitoringId");
            entity.Property(e => e.CentreStatus)
                .HasMaxLength(20)
                .HasColumnName("centreStatus");
            entity.Property(e => e.ChildId)
                .HasMaxLength(50)
                .HasColumnName("childId");
            entity.Property(e => e.CreatedBy).HasColumnName("createdBy");
            entity.Property(e => e.CreatedDate).HasColumnName("createdDate");
            entity.Property(e => e.Date).HasColumnName("date");
            entity.Property(e => e.Height).HasColumnName("height");
            entity.Property(e => e.HeightForAgeCat).HasColumnName("heightForAgeCat");
            entity.Property(e => e.HeightForAgeZscore).HasColumnName("heightForAgeZscore");
            entity.Property(e => e.LastUpdatedDate).HasColumnName("lastUpdatedDate");
            entity.Property(e => e.UpdatedBy).HasColumnName("updatedBy");
            entity.Property(e => e.Weight).HasColumnName("weight");
            entity.Property(e => e.WeightForAgeCat).HasColumnName("weightForAgeCat");
            entity.Property(e => e.WeightForAgeZscore).HasColumnName("weightForAgeZscore");
            entity.Property(e => e.WeightForHeightCat).HasColumnName("weightForHeightCat");
            entity.Property(e => e.WeightForHeightZscore).HasColumnName("weightForHeightZscore");

            entity.HasOne(d => d.Child).WithMany(p => p.TblGrowthMonitoringDailies)
                .HasPrincipalKey(p => p.ChildId)
                .HasForeignKey(d => d.ChildId)
                .HasConstraintName("FK__tblGrowth__child__7EF6D905");
        });

        modelBuilder.Entity<TblImmunizationList>(entity =>
        {
            entity.HasKey(e => e.VaccinationId).HasName("PK__tblImmun__BF4AE609EDBE777F");

            entity.ToTable("tblImmunizationList");

            entity.Property(e => e.VaccinationId)
                .ValueGeneratedNever()
                .HasColumnName("vaccinationId");
            entity.Property(e => e.Catageory)
                .HasMaxLength(100)
                .HasColumnName("catageory");
            entity.Property(e => e.DueAge).HasColumnName("dueAge");
            entity.Property(e => e.SiteOfVaccination).HasColumnName("siteOfVaccination");
            entity.Property(e => e.VaccinationName)
                .HasMaxLength(100)
                .HasColumnName("vaccinationName");
        });

        modelBuilder.Entity<TblNutritionTrackingDaily>(entity =>
        {
            entity.HasKey(e => e.MonitoringId).HasName("PK__tblNutri__8EFD2BE29491950F");

            entity.ToTable("tblNutritionTrackingDaily");

            entity.HasIndex(e => e.ChildId, "IX_tblNutritionTrackingDaily_childId");

            entity.Property(e => e.MonitoringId)
                .ValueGeneratedNever()
                .HasColumnName("monitoringId");
            entity.Property(e => e.AfternoonDietId).HasColumnName("afternoonDietId");
            entity.Property(e => e.AfternoonExtraDietId).HasColumnName("afternoonExtraDietId");
            entity.Property(e => e.CentreStatus)
                .HasMaxLength(20)
                .HasColumnName("centreStatus");
            entity.Property(e => e.ChildId)
                .HasMaxLength(50)
                .HasColumnName("childId");
            entity.Property(e => e.CreatedBy).HasColumnName("createdBy");
            entity.Property(e => e.CreatedDate).HasColumnName("createdDate");
            entity.Property(e => e.Date).HasColumnName("date");
            entity.Property(e => e.EveningDietId).HasColumnName("eveningDietId");
            entity.Property(e => e.EveningExtraDietId).HasColumnName("eveningExtraDietId");
            entity.Property(e => e.LastUpdatedDate).HasColumnName("lastUpdatedDate");
            entity.Property(e => e.MorningDietId).HasColumnName("morningDietId");
            entity.Property(e => e.MorningExtraDietId).HasColumnName("morningExtraDietId");
            entity.Property(e => e.UpdatedBy).HasColumnName("updatedBy");

            entity.HasOne(d => d.Child).WithMany(p => p.TblNutritionTrackingDailies)
                .HasPrincipalKey(p => p.ChildId)
                .HasForeignKey(d => d.ChildId)
                .HasConstraintName("FK__tblNutrit__child__55F4C372");
        });

        modelBuilder.Entity<TblNutritionTrackingMonthly>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblNutri__3213E83F3D69710E");

            entity.ToTable("tblNutritionTrackingMonthly");

            entity.HasIndex(e => e.ChildId, "IX_tblNutritionTrackingMonthly_childId");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CentreStatus)
                .HasMaxLength(20)
                .HasColumnName("centreStatus");
            entity.Property(e => e.ChildId)
                .HasMaxLength(50)
                .HasColumnName("childId");
            entity.Property(e => e.CreatedBy).HasColumnName("createdBy");
            entity.Property(e => e.CreatedDate).HasColumnName("createdDate");
            entity.Property(e => e.ExtraNutritionJson)
                .HasMaxLength(1000)
                .HasColumnName("extraNutritionJSON");
            entity.Property(e => e.ExtraNutritionS)
                .HasMaxLength(255)
                .HasColumnName("extraNutritionS");
            entity.Property(e => e.LastUpdatedDate).HasColumnName("lastUpdatedDate");
            entity.Property(e => e.MonthId).HasColumnName("monthId");
            entity.Property(e => e.NutritionJson)
                .HasMaxLength(1000)
                .HasColumnName("nutritionJSON");
            entity.Property(e => e.NutritionS)
                .HasMaxLength(255)
                .HasColumnName("nutritionS");
            entity.Property(e => e.UpdatedBy).HasColumnName("updatedBy");
            entity.Property(e => e.YearId).HasColumnName("yearId");

            entity.HasOne(d => d.Child).WithMany(p => p.TblNutritionTrackingMonthlies)
                .HasPrincipalKey(p => p.ChildId)
                .HasForeignKey(d => d.ChildId)
                .HasConstraintName("FK__tblNutrit__child__69FBBC1F");
        });

        modelBuilder.Entity<TblPatnerOrganitation>(entity =>
        {
            entity.HasKey(e => e.PatnerId).HasName("PK__tblPatne__FB49628ADE255DFF");

            entity.ToTable("tblPatnerOrganitation");

            entity.Property(e => e.PatnerId)
                .ValueGeneratedNever()
                .HasColumnName("patnerId");
            entity.Property(e => e.CentreStatus)
                .HasMaxLength(20)
                .HasColumnName("centreStatus");
            entity.Property(e => e.CreatedBy).HasColumnName("createdBy");
            entity.Property(e => e.CreatedDate).HasColumnName("createdDate");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.IsActive)
                .HasMaxLength(10)
                .HasColumnName("isActive");
            entity.Property(e => e.LastUpdatedDate).HasColumnName("lastUpdatedDate");
            entity.Property(e => e.MobileNumber)
                .HasMaxLength(15)
                .HasColumnName("mobileNumber");
            entity.Property(e => e.PatnerCode)
                .HasMaxLength(50)
                .HasColumnName("patnerCode");
            entity.Property(e => e.PatnerName)
                .HasMaxLength(100)
                .HasColumnName("patnerName");
            entity.Property(e => e.PatnerType).HasColumnName("patnerType");
            entity.Property(e => e.UpdatedBy).HasColumnName("updatedBy");
        });

        modelBuilder.Entity<TblPendingRegistration>(entity =>
        {
            entity.HasKey(e => e.PendingRegistrationId).HasName("tblPendingRegistration_pkey");

            entity.ToTable("tblPendingRegistration");

            entity.Property(e => e.PendingRegistrationId).HasColumnName("pendingRegistrationId");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("createdAt");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("email");
            entity.Property(e => e.MobileNumber).HasColumnName("mobileNumber");
            entity.Property(e => e.OtpEmail).HasColumnName("otpEmail");
            entity.Property(e => e.OtpMobile).HasColumnName("otpMobile");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .HasColumnName("passwordHash");
            entity.Property(e => e.Salt)
                .HasMaxLength(255)
                .HasColumnName("salt");
            entity.Property(e => e.UserName)
                .HasMaxLength(100)
                .HasColumnName("userName");
        });

        modelBuilder.Entity<TblRoleMenu>(entity =>
        {
            entity.HasKey(e => e.RoleMenuId).HasName("PK__tblRoleM__4E3921ECDDED8B79");

            entity.ToTable("tblRoleMenus");

            entity.HasIndex(e => e.MenuId, "IX_tblRoleMenus_menuId");

            entity.HasIndex(e => e.RoleId, "IX_tblRoleMenus_roleId");

            entity.Property(e => e.RoleMenuId).HasColumnName("roleMenuId");
            entity.Property(e => e.CanCreate).HasColumnName("canCreate");
            entity.Property(e => e.CanDelete).HasColumnName("canDelete");
            entity.Property(e => e.CanEdit).HasColumnName("canEdit");
            entity.Property(e => e.CanView).HasColumnName("canView");
            entity.Property(e => e.CreatedAt).HasColumnName("createdAt");
            entity.Property(e => e.Createdby)
                .HasPrecision(18)
                .HasColumnName("createdby");
            entity.Property(e => e.MenuId).HasColumnName("menuId");
            entity.Property(e => e.RoleId).HasColumnName("roleId");
            entity.Property(e => e.UpdatedAt).HasColumnName("updatedAt");
            entity.Property(e => e.UpdatedBy)
                .HasPrecision(18)
                .HasColumnName("updatedBy");

            entity.HasOne(d => d.Menu).WithMany(p => p.TblRoleMenus)
                .HasForeignKey(d => d.MenuId)
                .HasConstraintName("FK__tblRoleMe__menuI__571DF1D5");

            entity.HasOne(d => d.Role).WithMany(p => p.TblRoleMenus)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("FK__tblRoleMe__roleI__5629CD9C");
        });

        modelBuilder.Entity<TblUser>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("tblUsers_pkey");

            entity.ToTable("tblUsers");

            entity.Property(e => e.UserId).HasColumnName("userId");
            entity.Property(e => e.CreatedAt).HasColumnName("createdAt");
            entity.Property(e => e.Createdby).HasColumnName("createdby");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.IsEmailVerified).HasColumnName("isEmailVerified");
            entity.Property(e => e.IsMobileVerfied).HasColumnName("isMobileVerfied");
            entity.Property(e => e.IsOtpUsed).HasColumnName("isOtpUsed");
            entity.Property(e => e.Isloggedin).HasColumnName("isloggedin");
            entity.Property(e => e.Isrevoked)
                .HasDefaultValue(false)
                .HasColumnName("isrevoked");
            entity.Property(e => e.LastLogInDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("lastLogInDate");
            entity.Property(e => e.MobileNumber)
                .HasMaxLength(15)
                .HasColumnName("mobileNumber");
            entity.Property(e => e.NumberOflogin).HasColumnName("numberOflogin");
            entity.Property(e => e.OtpEmail).HasColumnName("otpEmail");
            entity.Property(e => e.OtpMobile).HasColumnName("otpMobile");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .HasColumnName("passwordHash");
            entity.Property(e => e.PasswordResetDate).HasColumnName("passwordResetDate");
            entity.Property(e => e.PatnerId).HasColumnName("patnerId");
            entity.Property(e => e.Refreshtoken)
                .HasMaxLength(250)
                .HasColumnName("refreshtoken");
            entity.Property(e => e.RoleId).HasColumnName("roleId");
            entity.Property(e => e.Salt)
                .HasMaxLength(255)
                .HasColumnName("salt");
            entity.Property(e => e.Tokenexpirydate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("tokenexpirydate");
            entity.Property(e => e.UpdatedAt).HasColumnName("updatedAt");
            entity.Property(e => e.UpdatedBy).HasColumnName("updatedBy");
            entity.Property(e => e.UserName)
                .HasMaxLength(100)
                .HasColumnName("userName");
            entity.Property(e => e.WrongloginAttempts).HasColumnName("wrongloginAttempts");
        });

        modelBuilder.Entity<TblUsersGeography>(entity =>
        {
            entity.HasKey(e => e.MappingId);

            entity.ToTable("tblUsersGeography");

            entity.HasIndex(e => e.BlockId, "IX_tblUsersGeography_blockId");

            entity.HasIndex(e => e.CenterId, "IX_tblUsersGeography_centerId");

            entity.HasIndex(e => e.GpId, "IX_tblUsersGeography_gpId");

            entity.HasIndex(e => e.StateId, "IX_tblUsersGeography_stateId");

            entity.HasIndex(e => e.VillageId, "IX_tblUsersGeography_villageId");

            entity.Property(e => e.MappingId).ValueGeneratedNever();
            entity.Property(e => e.BlockId).HasColumnName("blockId");
            entity.Property(e => e.CenterId).HasColumnName("centerId");
            entity.Property(e => e.CreatedAt).HasColumnName("createdAt");
            entity.Property(e => e.Createdby).HasColumnName("createdby");
            entity.Property(e => e.DistrictId).HasColumnName("districtId");
            entity.Property(e => e.GpId).HasColumnName("gpId");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.StateId).HasColumnName("stateId");
            entity.Property(e => e.UpdatedAt).HasColumnName("updatedAt");
            entity.Property(e => e.UpdatedBy).HasColumnName("updatedBy");
            entity.Property(e => e.UserId).HasColumnName("userId");
            entity.Property(e => e.VillageId).HasColumnName("villageId");

            entity.HasOne(d => d.Block).WithMany(p => p.TblUsersGeographies)
                .HasForeignKey(d => d.BlockId)
                .HasConstraintName("FK_tblUsersGeography_locationBlocks");

            entity.HasOne(d => d.Center).WithMany(p => p.TblUsersGeographies)
                .HasForeignKey(d => d.CenterId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tblUsersGeography_centerStructure");

            entity.HasOne(d => d.Gp).WithMany(p => p.TblUsersGeographies)
                .HasForeignKey(d => d.GpId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tblUsersGeography_locationGP");

            entity.HasOne(d => d.State).WithMany(p => p.TblUsersGeographies)
                .HasForeignKey(d => d.StateId)
                .HasConstraintName("FK_tblUsersGeography_locationStates");

            entity.HasOne(d => d.Village).WithMany(p => p.TblUsersGeographies)
                .HasForeignKey(d => d.VillageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tblUsersGeography_locationVillage");
        });

        modelBuilder.Entity<Tbllabel>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tbllabel_pkey");

            entity.ToTable("tbllabel");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("createdAt");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100)
                .HasColumnName("createdBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.LabelMasterId).HasColumnName("labelMasterId");
            entity.Property(e => e.LabelValue).HasColumnName("labelValue");
            entity.Property(e => e.LblKey).HasColumnName("lblKey");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updatedAt");
            entity.Property(e => e.UpdatedBy)
                .HasMaxLength(100)
                .HasColumnName("updatedBy");

            entity.HasOne(d => d.LabelMaster).WithMany(p => p.Tbllabels)
                .HasPrincipalKey(p => p.ScreenId)
                .HasForeignKey(d => d.LabelMasterId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("tbllabel_tbllabelmaster_screenid_fk");
        });

        modelBuilder.Entity<TbllabelMaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tbllabelMaster_pkey");

            entity.ToTable("tbllabelMaster");

            entity.HasIndex(e => e.ScreenId, "tbllabelmaster_screenid_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("createdAt");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100)
                .HasColumnName("createdBy");
            entity.Property(e => e.Icon).HasColumnName("icon");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.LblKey).HasColumnName("lblKey");
            entity.Property(e => e.LblText).HasColumnName("lblText");
            entity.Property(e => e.ScreenId).HasColumnName("screenID");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updatedAt");
            entity.Property(e => e.UpdatedBy)
                .HasMaxLength(100)
                .HasColumnName("updatedBy");
        });

        modelBuilder.Entity<Tblusermastercache>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("tblusermastercache_pkey");

            entity.ToTable("tblusermastercache");

            entity.HasIndex(e => e.CachedJson, "idx_cache_json_gin")
                .HasMethod("gin")
                .HasOperators(new[] { "jsonb_path_ops" });

            entity.Property(e => e.UserId).ValueGeneratedNever();
            entity.Property(e => e.CachedJson).HasColumnType("jsonb");
            entity.Property(e => e.CachedSizeMb).HasComputedColumnSql("((octet_length((\"CachedJson\")::text))::numeric / 1048576.0)", true);
            entity.Property(e => e.CreatedOn)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.IsRefreshing).HasDefaultValue(false);
            entity.Property(e => e.UpdatedOn)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
