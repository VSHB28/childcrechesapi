using System;
using System.Collections.Generic;
using ChildCreches.Models.Scaffolded;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Data.Scaffolded;

public partial class TmpContext : DbContext
{
    public TmpContext(DbContextOptions<TmpContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<FlagValue> FlagValues { get; set; }

    public virtual DbSet<FlagValues_Backup> FlagValues_Backups { get; set; }

    public virtual DbSet<OtpCache> OtpCaches { get; set; }

    public virtual DbSet<centerStructure> centerStructures { get; set; }

    public virtual DbSet<childRegistrationAdmission> childRegistrationAdmissions { get; set; }

    public virtual DbSet<locationBlock> locationBlocks { get; set; }

    public virtual DbSet<locationBlocks_ML> locationBlocks_MLs { get; set; }

    public virtual DbSet<locationDistrict> locationDistricts { get; set; }

    public virtual DbSet<locationDistricts_ML> locationDistricts_MLs { get; set; }

    public virtual DbSet<locationGP> locationGPs { get; set; }

    public virtual DbSet<locationGP_ML> locationGP_MLs { get; set; }

    public virtual DbSet<locationState> locationStates { get; set; }

    public virtual DbSet<locationStates_ML> locationStates_MLs { get; set; }

    public virtual DbSet<locationVillage> locationVillages { get; set; }

    public virtual DbSet<locationVillage_ML> locationVillage_MLs { get; set; }

    public virtual DbSet<mstMenu> mstMenus { get; set; }

    public virtual DbSet<mstMobileMenu> mstMobileMenus { get; set; }

    public virtual DbSet<mstRole> mstRoles { get; set; }

    public virtual DbSet<mstflag> mstflags { get; set; }

    public virtual DbSet<newtable> newtables { get; set; }

    public virtual DbSet<tblChildAttendanceDaily> tblChildAttendanceDailies { get; set; }

    public virtual DbSet<tblChildAttendanceMonthly> tblChildAttendanceMonthlies { get; set; }

    public virtual DbSet<tblChildCategory> tblChildCategories { get; set; }

    public virtual DbSet<tblChildImmunization> tblChildImmunizations { get; set; }

    public virtual DbSet<tblChildTransfer> tblChildTransfers { get; set; }

    public virtual DbSet<tblGrowthMonitoringDaily> tblGrowthMonitoringDailies { get; set; }

    public virtual DbSet<tblHouseholdRegistration> tblHouseholdRegistrations { get; set; }

    public virtual DbSet<tblImmunizationList> tblImmunizationLists { get; set; }

    public virtual DbSet<tblNutritionTrackingDaily> tblNutritionTrackingDailies { get; set; }

    public virtual DbSet<tblNutritionTrackingMonthly> tblNutritionTrackingMonthlies { get; set; }

    public virtual DbSet<tblPatnerOrganitation> tblPatnerOrganitations { get; set; }

    public virtual DbSet<tblPendingRegistration> tblPendingRegistrations { get; set; }

    public virtual DbSet<tblRoleMenu> tblRoleMenus { get; set; }

    public virtual DbSet<tblUser> tblUsers { get; set; }

    public virtual DbSet<tblUsersGeography> tblUsersGeographies { get; set; }

    public virtual DbSet<tbllabel> tbllabels { get; set; }

    public virtual DbSet<tbllabelMaster> tbllabelMasters { get; set; }

    public virtual DbSet<tblusermastercache> tblusermastercaches { get; set; }

    public virtual DbSet<ttest> ttests { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("pgagent", "pgagent");

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("AuditLogs_pkey");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
        });

        modelBuilder.Entity<FlagValue>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("flagvalues_pk");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);

            entity.HasOne(d => d.Flag).WithMany(p => p.FlagValues).HasConstraintName("FK_FlagValues_mstflag");
        });

        modelBuilder.Entity<OtpCache>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("OtpCaches_pkey");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsUsed).HasDefaultValue(false);
        });

        modelBuilder.Entity<centerStructure>(entity =>
        {
            entity.HasKey(e => e.centreId).HasName("centerStructure_pkey");

            entity.Property(e => e.centreId).UseIdentityAlwaysColumn();
            entity.Property(e => e.isactive).HasDefaultValue(false);
            entity.Property(e => e.isdeleted).HasDefaultValue(false);

            entity.HasOne(d => d.partner).WithMany(p => p.centerStructures)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_centerStructure_partnerId");
        });

        modelBuilder.Entity<childRegistrationAdmission>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PK__childReg__3213E83F8AAFAA1F");

            entity.Property(e => e.id).ValueGeneratedNever();
        });

        modelBuilder.Entity<locationBlock>(entity =>
        {
            entity.HasKey(e => e.BlockId).HasName("locationBlocks_pkey");

            entity.HasOne(d => d.District).WithMany(p => p.locationBlocks).HasConstraintName("locationBlocks_DistrictId_fkey");
        });

        modelBuilder.Entity<locationBlocks_ML>(entity =>
        {
            entity.HasKey(e => e.BlockTranslationId).HasName("locationBlocks_ML_pkey");

            entity.HasOne(d => d.Block).WithMany(p => p.locationBlocks_MLs).HasConstraintName("locationBlocks_ML_BlockId_fkey");

            entity.HasOne(d => d.District).WithMany(p => p.locationBlocks_MLs).HasConstraintName("locationBlocks_ML_DistrictId_fkey");
        });

        modelBuilder.Entity<locationDistrict>(entity =>
        {
            entity.HasKey(e => e.DistrictId).HasName("locationDistricts_pkey");

            entity.HasOne(d => d.State).WithMany(p => p.locationDistricts).HasConstraintName("locationDistricts_StateId_fkey");
        });

        modelBuilder.Entity<locationDistricts_ML>(entity =>
        {
            entity.HasKey(e => e.DistrictTranslationId).HasName("locationDistricts_ML_pkey");

            entity.HasOne(d => d.District).WithMany(p => p.locationDistricts_MLs).HasConstraintName("locationDistricts_ML_DistrictId_fkey");

            entity.HasOne(d => d.State).WithMany(p => p.locationDistricts_MLs).HasConstraintName("locationDistricts_ML_StateId_fkey");
        });

        modelBuilder.Entity<locationGP>(entity =>
        {
            entity.HasKey(e => e.GpId).HasName("locationGP_pkey");

            entity.HasOne(d => d.Block).WithMany(p => p.locationGPs).HasConstraintName("locationGP_BlockId_fkey");
        });

        modelBuilder.Entity<locationGP_ML>(entity =>
        {
            entity.HasKey(e => e.GpTranslationId).HasName("locationGP_ML_pkey");

            entity.HasOne(d => d.Block).WithMany(p => p.locationGP_MLs).HasConstraintName("locationGP_ML_BlockId_fkey");

            entity.HasOne(d => d.Gp).WithMany(p => p.locationGP_MLs).HasConstraintName("locationGP_ML_GpId_fkey");
        });

        modelBuilder.Entity<locationState>(entity =>
        {
            entity.HasKey(e => e.StateId).HasName("locationStates_pkey");
        });

        modelBuilder.Entity<locationStates_ML>(entity =>
        {
            entity.HasKey(e => e.StateTranslationId).HasName("locationStates_ML_pkey");

            entity.HasOne(d => d.State).WithMany(p => p.locationStates_MLs).HasConstraintName("locationStates_ML_StateId_fkey");
        });

        modelBuilder.Entity<locationVillage>(entity =>
        {
            entity.HasKey(e => e.VillageId).HasName("locationVillage_pkey");

            entity.HasOne(d => d.Gp).WithMany(p => p.locationVillages).HasConstraintName("locationVillage_GpId_fkey");
        });

        modelBuilder.Entity<locationVillage_ML>(entity =>
        {
            entity.HasKey(e => e.VillageTranslationId).HasName("locationVillage_ML_pkey");

            entity.HasOne(d => d.Block).WithMany(p => p.locationVillage_MLs).HasConstraintName("locationVillage_ML_BlockId_fkey");

            entity.HasOne(d => d.Gp).WithMany(p => p.locationVillage_MLs).HasConstraintName("locationVillage_ML_GpId_fkey");

            entity.HasOne(d => d.Village).WithMany(p => p.locationVillage_MLs).HasConstraintName("locationVillage_ML_VillageId_fkey");
        });

        modelBuilder.Entity<mstMenu>(entity =>
        {
            entity.HasKey(e => e.menu_id).HasName("PK__mstMenus__4CA0FADCAB915AAF");
        });

        modelBuilder.Entity<mstMobileMenu>(entity =>
        {
            entity.HasKey(e => e.Valueid).HasName("mstmobilemenus_pk");

            entity.Property(e => e.Valueid).UseIdentityAlwaysColumn();
            entity.Property(e => e.MenuId).ValueGeneratedOnAdd();
            entity.Property(e => e.languageId).HasDefaultValue(1);
        });

        modelBuilder.Entity<mstRole>(entity =>
        {
            entity.HasKey(e => e.roleId).HasName("PK__mstRoles__CD98462AAF038023");
        });

        modelBuilder.Entity<mstflag>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("mstflag_pkey");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<tblChildAttendanceDaily>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PK__tblChild__3213E83F303C4C3A");

            entity.Property(e => e.id).ValueGeneratedNever();

            entity.HasOne(d => d.child).WithMany(p => p.tblChildAttendanceDailies)
                .HasPrincipalKey(p => p.childId)
                .HasForeignKey(d => d.childId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__tblChildA__child__1F98B2C1");
        });

        modelBuilder.Entity<tblChildAttendanceMonthly>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PK__tblChild__3213E83F826A7815");

            entity.Property(e => e.id).ValueGeneratedNever();

            entity.HasOne(d => d.child).WithMany(p => p.tblChildAttendanceMonthlies)
                .HasPrincipalKey(p => p.childId)
                .HasForeignKey(d => d.childId)
                .HasConstraintName("FK__tblChildA__child__42E1EEFE");
        });

        modelBuilder.Entity<tblChildCategory>(entity =>
        {
            entity.HasKey(e => e.categoriesId).HasName("PK__tblChild__52A9713880C2483E");

            entity.Property(e => e.categoriesId).ValueGeneratedNever();
        });

        modelBuilder.Entity<tblChildImmunization>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PK__tblChild__3213E83F938C8F73");

            entity.Property(e => e.id).ValueGeneratedNever();

            entity.HasOne(d => d.child).WithMany(p => p.tblChildImmunizations)
                .HasPrincipalKey(p => p.childId)
                .HasForeignKey(d => d.childId)
                .HasConstraintName("FK__tblChildI__child__7FEAFD3E");

            entity.HasOne(d => d.vaccination).WithMany(p => p.tblChildImmunizations).HasConstraintName("FK__tblChildI__vacci__00DF2177");
        });

        modelBuilder.Entity<tblChildTransfer>(entity =>
        {
            entity.HasKey(e => e.childTrackingId).HasName("PK__tblChild__37161B471DA4EA08");

            entity.Property(e => e.childTrackingId).ValueGeneratedNever();

            entity.HasOne(d => d.child).WithMany(p => p.tblChildTransfers)
                .HasPrincipalKey(p => p.childId)
                .HasForeignKey(d => d.childId)
                .HasConstraintName("FK__tblChildT__child__1AD3FDA4");

            entity.HasOne(d => d.currentCategoryNavigation).WithMany(p => p.tblChildTransfercurrentCategoryNavigations).HasConstraintName("FK__tblChildT__curre__1DB06A4F");

            entity.HasOne(d => d.newCategoryNavigation).WithMany(p => p.tblChildTransfernewCategoryNavigations).HasConstraintName("FK__tblChildT__newCa__1EA48E88");
        });

        modelBuilder.Entity<tblGrowthMonitoringDaily>(entity =>
        {
            entity.HasKey(e => e.monitoringId).HasName("PK__tblGrowt__8EFD2BE2477A9A22");

            entity.Property(e => e.monitoringId).ValueGeneratedNever();

            entity.HasOne(d => d.child).WithMany(p => p.tblGrowthMonitoringDailies)
                .HasPrincipalKey(p => p.childId)
                .HasForeignKey(d => d.childId)
                .HasConstraintName("FK__tblGrowth__child__7EF6D905");
        });

        modelBuilder.Entity<tblHouseholdRegistration>(entity =>
        {
            entity.HasKey(e => e.HouseholdId).HasName("tblHouseholdRegistration_pkey");

            entity.Property(e => e.HouseholdId).UseIdentityAlwaysColumn();
            entity.Property(e => e.AdultsAbove18).HasDefaultValue(1);
            entity.Property(e => e.Children3to6).HasDefaultValue(0);
            entity.Property(e => e.Children6to18).HasDefaultValue(0);
            entity.Property(e => e.ChildrenUnder3).HasDefaultValue(0);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            entity.Property(e => e.PregnantWomen).HasDefaultValue(0);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        modelBuilder.Entity<tblImmunizationList>(entity =>
        {
            entity.HasKey(e => e.vaccinationId).HasName("PK__tblImmun__BF4AE609EDBE777F");

            entity.Property(e => e.vaccinationId).ValueGeneratedNever();
        });

        modelBuilder.Entity<tblNutritionTrackingDaily>(entity =>
        {
            entity.HasKey(e => e.monitoringId).HasName("PK__tblNutri__8EFD2BE29491950F");

            entity.Property(e => e.monitoringId).ValueGeneratedNever();

            entity.HasOne(d => d.child).WithMany(p => p.tblNutritionTrackingDailies)
                .HasPrincipalKey(p => p.childId)
                .HasForeignKey(d => d.childId)
                .HasConstraintName("FK__tblNutrit__child__55F4C372");
        });

        modelBuilder.Entity<tblNutritionTrackingMonthly>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PK__tblNutri__3213E83F3D69710E");

            entity.Property(e => e.id).ValueGeneratedNever();

            entity.HasOne(d => d.child).WithMany(p => p.tblNutritionTrackingMonthlies)
                .HasPrincipalKey(p => p.childId)
                .HasForeignKey(d => d.childId)
                .HasConstraintName("FK__tblNutrit__child__69FBBC1F");
        });

        modelBuilder.Entity<tblPatnerOrganitation>(entity =>
        {
            entity.HasKey(e => e.patnerId).HasName("PK__tblPatne__FB49628ADE255DFF");

            entity.Property(e => e.patnerId).ValueGeneratedNever();
        });

        modelBuilder.Entity<tblPendingRegistration>(entity =>
        {
            entity.HasKey(e => e.pendingRegistrationId).HasName("tblPendingRegistration_pkey");

            entity.Property(e => e.createdAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        modelBuilder.Entity<tblRoleMenu>(entity =>
        {
            entity.HasKey(e => e.roleMenuId).HasName("PK__tblRoleM__4E3921ECDDED8B79");

            entity.HasOne(d => d.menu).WithMany(p => p.tblRoleMenus).HasConstraintName("FK__tblRoleMe__menuI__571DF1D5");

            entity.HasOne(d => d.role).WithMany(p => p.tblRoleMenus).HasConstraintName("FK__tblRoleMe__roleI__5629CD9C");
        });

        modelBuilder.Entity<tblUser>(entity =>
        {
            entity.HasKey(e => e.userId).HasName("tblUsers_pkey");

            entity.Property(e => e.userId).UseIdentityAlwaysColumn();
            entity.Property(e => e.isrevoked).HasDefaultValue(false);
        });

        modelBuilder.Entity<tblUsersGeography>(entity =>
        {
            entity.HasKey(e => e.MappingId).HasName("tblUsersGeography_pkey");

            entity.Property(e => e.MappingId).UseIdentityAlwaysColumn();

            entity.HasOne(d => d.Block).WithMany(p => p.tblUsersGeographies).HasConstraintName("tblusersgeography_locationblocks_fk");

            entity.HasOne(d => d.Center).WithMany(p => p.tblUsersGeographies)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("tblusersgeography_centerstructure_fk");

            entity.HasOne(d => d.District).WithMany(p => p.tblUsersGeographies).HasConstraintName("tblusersgeography_locationdistricts_fk");

            entity.HasOne(d => d.Gp).WithMany(p => p.tblUsersGeographies)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("tblusersgeography_locationgp_fk");

            entity.HasOne(d => d.State).WithMany(p => p.tblUsersGeographies).HasConstraintName("tblusersgeography_locationstates_fk");

            entity.HasOne(d => d.Village).WithMany(p => p.tblUsersGeographies)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("tblusersgeography_locationvillage_fk");
        });

        modelBuilder.Entity<tbllabel>(entity =>
        {
            entity.HasKey(e => e.id).HasName("tbllabel_pkey");

            entity.Property(e => e.isactive).HasDefaultValue(true);
        });

        modelBuilder.Entity<tbllabelMaster>(entity =>
        {
            entity.HasKey(e => e.labelMasterId).HasName("tbllabelMaster_pkey");

            entity.Property(e => e.labelMasterId).UseIdentityAlwaysColumn();
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<tblusermastercache>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tblusermastercache_pkey");

            entity.HasIndex(e => e.CachedJson, "idx_cache_json_gin")
                .HasMethod("gin")
                .HasOperators(new[] { "jsonb_path_ops" });

            entity.Property(e => e.Id).UseIdentityAlwaysColumn();
            entity.Property(e => e.CachedSizeMb).HasComputedColumnSql("((octet_length((\"CachedJson\")::text))::numeric / 1048576.0)", true);
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("now()");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            entity.Property(e => e.IsRefreshing).HasDefaultValue(false);
            entity.Property(e => e.UpdatedOn).HasDefaultValueSql("now()");
        });

        modelBuilder.Entity<ttest>(entity =>
        {
            entity.HasKey(e => e.id).HasName("ttest_pkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
