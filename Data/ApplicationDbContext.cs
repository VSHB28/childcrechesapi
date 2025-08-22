using System;
using System.Collections.Generic;
using ChildApp_BRD.Models;
using Microsoft.EntityFrameworkCore;

namespace ChildApp_BRD.Data;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ExceptionLog> ExceptionLogs { get; set; }

    public virtual DbSet<Gender> Genders { get; set; }

    public virtual DbSet<LocationBlock> LocationBlocks { get; set; }

    public virtual DbSet<LocationDistrict> LocationDistricts { get; set; }

    public virtual DbSet<LocationState> LocationStates { get; set; }

    public virtual DbSet<LocationVillage> LocationVillages { get; set; }

    public virtual DbSet<Menu> Menus { get; set; }

    public virtual DbSet<PendingRegistration> PendingRegistrations { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<RoleMenu> RoleMenus { get; set; }

    public virtual DbSet<Setting> Settings { get; set; }

    public virtual DbSet<TblComman> TblCommen { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserDetail> UserDetails { get; set; }

    public virtual DbSet<UserMenu> UserMenus { get; set; }

    public virtual DbSet<UserRole> UserRoles { get; set; }

    public virtual DbSet<VerificationCode> VerificationCodes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Configuration is handled by dependency injection in Program.cs
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ExceptionLog>(entity =>
        {
            entity.HasKey(e => e.ExceptionLogId).HasName("p_k_exception_logs");

            entity.HasOne(d => d.User).WithMany(p => p.ExceptionLogs).HasConstraintName("f_k_exception_logs__users_user_id");
        });

        modelBuilder.Entity<Gender>(entity =>
        {
            entity.HasKey(e => e.GenderId).HasName("genders_pkey");
        });

        modelBuilder.Entity<LocationBlock>(entity =>
        {
            entity.HasKey(e => e.BlockId).HasName("p_k_location_blocks");

            entity.HasOne(d => d.District).WithMany(p => p.LocationBlocks).HasConstraintName("f_k_location_blocks__location_districts_district_id");
        });

        modelBuilder.Entity<LocationDistrict>(entity =>
        {
            entity.HasKey(e => e.DistrictId).HasName("p_k_location_districts");

            entity.HasOne(d => d.State).WithMany(p => p.LocationDistricts).HasConstraintName("f_k_location_districts__location_states_state_id");
        });

        modelBuilder.Entity<LocationState>(entity =>
        {
            entity.HasKey(e => e.StateId).HasName("p_k_location_states");
        });

        modelBuilder.Entity<LocationVillage>(entity =>
        {
            entity.HasKey(e => e.VillageId).HasName("p_k_location_villages");

            entity.HasOne(d => d.Block).WithMany(p => p.LocationVillages).HasConstraintName("f_k_location_villages_location_blocks_block_id");
        });

        modelBuilder.Entity<Menu>(entity =>
        {
            entity.HasKey(e => e.MenuId).HasName("p_k_menus");

            entity.HasOne(d => d.ParentMenu).WithMany(p => p.InverseParentMenu).HasConstraintName("f_k_menus_menus_parent_menu_id");
        });

        modelBuilder.Entity<PendingRegistration>(entity =>
        {
            entity.HasKey(e => e.PendingRegistrationId).HasName("p_k_pending_registrations");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("p_k_roles");
        });

        modelBuilder.Entity<RoleMenu>(entity =>
        {
            entity.HasKey(e => e.RoleMenuId).HasName("p_k_role_menus");

            entity.HasOne(d => d.Menu).WithMany(p => p.RoleMenus).HasConstraintName("f_k_role_menus_menus_menu_id");

            entity.HasOne(d => d.Role).WithMany(p => p.RoleMenus).HasConstraintName("f_k_role_menus_roles_role_id");
        });

        modelBuilder.Entity<Setting>(entity =>
        {
            entity.HasKey(e => e.SettingId).HasName("p_k_settings");
        });

        modelBuilder.Entity<TblComman>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tbl_commen_pkey");

            entity.Property(e => e.CreatedOn).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("p_k_users");

            entity.Property(e => e.Isloggedin).HasDefaultValue(false);
            entity.Property(e => e.Isotpused).HasDefaultValue(false);
        });

        modelBuilder.Entity<UserDetail>(entity =>
        {
            entity.HasKey(e => e.UserDetailId).HasName("p_k_user_details");

            entity.HasOne(d => d.User).WithOne(p => p.UserDetail).HasConstraintName("f_k_user_details_users_user_id");
        });

        modelBuilder.Entity<UserMenu>(entity =>
        {
            entity.HasKey(e => e.UserMenuId).HasName("p_k_user_menus");

            entity.HasOne(d => d.Menu).WithMany(p => p.UserMenus).HasConstraintName("f_k_user_menus_menus_menu_id");

            entity.HasOne(d => d.User).WithMany(p => p.UserMenus).HasConstraintName("f_k_user_menus_users_user_id");
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(e => e.UserRoleId).HasName("p_k_user_roles");

            entity.HasOne(d => d.Role).WithMany(p => p.UserRoles).HasConstraintName("f_k_user_roles_roles_role_id");

            entity.HasOne(d => d.User).WithMany(p => p.UserRoles).HasConstraintName("f_k_user_roles_users_user_id");
        });

        modelBuilder.Entity<VerificationCode>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("verification_codes_pkey");

            entity.Property(e => e.Attempts).HasDefaultValue(0);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsUsed).HasDefaultValue(false);
            entity.Property(e => e.MaxAttempts).HasDefaultValue(3);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
