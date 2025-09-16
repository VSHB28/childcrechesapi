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

    public virtual DbSet<Flagvalue> Flagvalues { get; set; }

    public virtual DbSet<Flagvaluesml> Flagvaluesmls { get; set; }

    public virtual DbSet<Locationblock> Locationblocks { get; set; }

    public virtual DbSet<Locationblocksml> Locationblocksmls { get; set; }

    public virtual DbSet<Locationdistrict> Locationdistricts { get; set; }

    public virtual DbSet<Locationdistrictsml> Locationdistrictsmls { get; set; }

    public virtual DbSet<Locationgp> Locationgps { get; set; }

    public virtual DbSet<Locationgpml> Locationgpmls { get; set; }

    public virtual DbSet<Locationstate> Locationstates { get; set; }

    public virtual DbSet<Locationstatesml> Locationstatesmls { get; set; }

    public virtual DbSet<Mstflag> Mstflags { get; set; }

    public virtual DbSet<Mstmenu> Mstmenus { get; set; }

    public virtual DbSet<Mstorganizationstructure> Mstorganizationstructures { get; set; }

    public virtual DbSet<Mstrole> Mstroles { get; set; }

    public virtual DbSet<Tblpendingregistrationid> Tblpendingregistrationids { get; set; }

    public virtual DbSet<Tblrolemenu> Tblrolemenus { get; set; }

    public virtual DbSet<Tbluser> Tblusers { get; set; }

    public virtual DbSet<Tblusersgeography> Tblusersgeographies { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("pgagent", "pgagent");

        modelBuilder.Entity<Flagvalue>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("flagvalues_pkey");

            entity.ToTable("flagvalues");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Flagcode).HasColumnName("flagcode");
            entity.Property(e => e.Isdeleted)
                .HasDefaultValue(false)
                .HasColumnName("isdeleted");
            entity.Property(e => e.Sequence).HasColumnName("sequence");
            entity.Property(e => e.Value)
                .HasMaxLength(200)
                .HasColumnName("value");
            entity.Property(e => e.Valueid).HasColumnName("valueid");

            entity.HasOne(d => d.FlagcodeNavigation).WithMany(p => p.Flagvalues)
                .HasPrincipalKey(p => p.Flagcode)
                .HasForeignKey(d => d.Flagcode)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_flagvalues_flag");
        });

        modelBuilder.Entity<Flagvaluesml>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("flagvaluesml_pkey");

            entity.ToTable("flagvaluesml");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Flagvalueid).HasColumnName("flagvalueid");
            entity.Property(e => e.Languagecode).HasColumnName("languagecode");
            entity.Property(e => e.Translatedvalue)
                .HasMaxLength(200)
                .HasColumnName("translatedvalue");

            entity.HasOne(d => d.Flagvalue).WithMany(p => p.Flagvaluesmls)
                .HasForeignKey(d => d.Flagvalueid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_flagvaluesml_flag");
        });

        modelBuilder.Entity<Locationblock>(entity =>
        {
            entity.HasKey(e => e.Blockid).HasName("locationblocks_pkey");

            entity.ToTable("locationblocks");

            entity.Property(e => e.Blockid).HasColumnName("blockid");
            entity.Property(e => e.Blockcode)
                .HasMaxLength(50)
                .HasColumnName("blockcode");
            entity.Property(e => e.Blockname)
                .HasMaxLength(50)
                .HasColumnName("blockname");
            entity.Property(e => e.Districtid).HasColumnName("districtid");
            entity.Property(e => e.Isactive)
                .HasDefaultValue(true)
                .HasColumnName("isactive");

            entity.HasOne(d => d.District).WithMany(p => p.Locationblocks)
                .HasForeignKey(d => d.Districtid)
                .HasConstraintName("fk_locationblocks_district");
        });

        modelBuilder.Entity<Locationblocksml>(entity =>
        {
            entity.HasKey(e => e.Blocktranslationid).HasName("locationblocks_ml_pkey");

            entity.ToTable("locationblocksml");

            entity.HasIndex(e => new { e.Blockid, e.Languagecode }, "uq_locationblocks_ml").IsUnique();

            entity.Property(e => e.Blocktranslationid).HasColumnName("blocktranslationid");
            entity.Property(e => e.Blockid).HasColumnName("blockid");
            entity.Property(e => e.Districtid).HasColumnName("districtid");
            entity.Property(e => e.Stateid).HasColumnName("stateid");
            entity.Property(e => e.Blockname)
                .HasMaxLength(100)
                .HasColumnName("blockname");
            entity.Property(e => e.Languagecode).HasColumnName("languagecode");

            entity.HasOne(d => d.Block).WithMany(p => p.Locationblocksmls)
                .HasForeignKey(d => d.Blockid)
                .HasConstraintName("fk_locationblocks_ml");
        });

        modelBuilder.Entity<Locationdistrict>(entity =>
        {
            entity.HasKey(e => e.Districtid).HasName("locationdistricts_pkey");

            entity.ToTable("locationdistricts");

            entity.Property(e => e.Districtid).HasColumnName("districtid");
            entity.Property(e => e.Districtcode)
                .HasMaxLength(50)
                .HasColumnName("districtcode");
            entity.Property(e => e.Districtname)
                .HasMaxLength(50)
                .HasColumnName("districtname");
            entity.Property(e => e.Isactive)
                .HasDefaultValue(true)
                .HasColumnName("isactive");
            entity.Property(e => e.Stateid).HasColumnName("stateid");

            entity.HasOne(d => d.State).WithMany(p => p.Locationdistricts)
                .HasForeignKey(d => d.Stateid)
                .HasConstraintName("locationdistricts_locationstates_fk");
        });

        modelBuilder.Entity<Locationdistrictsml>(entity =>
        {
            entity.HasKey(e => e.Districttranslationid).HasName("locationdistricts_ml_pkey");

            entity.ToTable("locationdistrictsml");

            entity.HasIndex(e => new { e.Districtid, e.Languagecode }, "uq_locationdistricts_ml").IsUnique();

            entity.Property(e => e.Districttranslationid).HasColumnName("districttranslationid");
            entity.Property(e => e.Districtid).HasColumnName("districtid");
            entity.Property(e => e.Stateid).HasColumnName("stateid");
            entity.Property(e => e.Districtname)
                .HasMaxLength(100)
                .HasColumnName("districtname");
            entity.Property(e => e.Languagecode).HasColumnName("languagecode");

            entity.HasOne(d => d.District).WithMany(p => p.Locationdistrictsmls)
                .HasForeignKey(d => d.Districtid)
                .HasConstraintName("fk_locationdistricts_ml_district");
        });

        modelBuilder.Entity<Locationgp>(entity =>
        {
            entity.HasKey(e => e.Villageid).HasName("locationgp_pkey");

            entity.ToTable("locationgp");

            entity.Property(e => e.Villageid).HasColumnName("villageid");
            entity.Property(e => e.Blockid).HasColumnName("blockid");
            entity.Property(e => e.Isactive)
                .HasDefaultValue(true)
                .HasColumnName("isactive");
            entity.Property(e => e.Pincode)
                .HasMaxLength(50)
                .HasColumnName("pincode");
            entity.Property(e => e.Villagecode)
                .HasMaxLength(50)
                .HasColumnName("villagecode");
            entity.Property(e => e.Villagename)
                .HasMaxLength(50)
                .HasColumnName("villagename");

            entity.HasOne(d => d.Block).WithMany(p => p.Locationgps)
                .HasForeignKey(d => d.Blockid)
                .HasConstraintName("fk_locationgp_block");
        });

        modelBuilder.Entity<Locationgpml>(entity =>
        {
            entity.HasKey(e => e.Villagetranslationid).HasName("locationgp_ml_pkey");

            entity.ToTable("locationgpml");

            entity.HasIndex(e => new { e.Villageid, e.Languagecode }, "uq_locationgp_ml").IsUnique();

            entity.Property(e => e.Villagetranslationid).HasColumnName("villagetranslationid");
            entity.Property(e => e.Villageid).HasColumnName("villageid");
            entity.Property(e => e.Blockid).HasColumnName("blockid");
            entity.Property(e => e.Districtid).HasColumnName("districtid");
            entity.Property(e => e.Stateid).HasColumnName("stateid");
            entity.Property(e => e.Languagecode).HasColumnName("languagecode");
            entity.Property(e => e.Villagename)
                .HasMaxLength(100)
                .HasColumnName("villagename");

            entity.HasOne(d => d.Village).WithMany(p => p.Locationgpmls)
                .HasForeignKey(d => d.Villageid)
                .HasConstraintName("fk_locationgp_ml");
        });

        modelBuilder.Entity<Locationstate>(entity =>
        {
            entity.HasKey(e => e.Stateid).HasName("locationstates_pkey");

            entity.ToTable("locationstates");

            entity.Property(e => e.Stateid).HasColumnName("stateid");
            entity.Property(e => e.Isactive)
                .HasDefaultValue(true)
                .HasColumnName("isactive");
            entity.Property(e => e.Statecode)
                .HasMaxLength(50)
                .HasColumnName("statecode");
            entity.Property(e => e.Statenode)
                .HasMaxLength(50)
                .HasColumnName("statenode");
        });

        modelBuilder.Entity<Locationstatesml>(entity =>
        {
            entity.HasKey(e => e.Statetranslationid).HasName("locationstatesml_pkey");

            entity.ToTable("locationstatesml");

            entity.HasIndex(e => new { e.Stateid, e.Languagecode }, "uq_locationstatesml").IsUnique();

            entity.Property(e => e.Statetranslationid).HasColumnName("statetranslationid");
            entity.Property(e => e.Languagecode).HasColumnName("languagecode");
            entity.Property(e => e.Stateid).HasColumnName("stateid");
            entity.Property(e => e.Statename)
                .HasMaxLength(100)
                .HasColumnName("statename");

            entity.HasOne(d => d.State).WithMany(p => p.Locationstatesmls)
                .HasForeignKey(d => d.Stateid)
                .HasConstraintName("fk_locationstatesml_state");
        });

        modelBuilder.Entity<Mstflag>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("mstflag_pkey");

            entity.ToTable("mstflag");

            entity.HasIndex(e => e.Flagcode, "uq_mstflag_flagcode").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Flagcode).HasColumnName("flagcode");
            entity.Property(e => e.Flagname)
                .HasMaxLength(100)
                .HasColumnName("flagname");
        });

        modelBuilder.Entity<Mstmenu>(entity =>
        {
            entity.HasKey(e => e.Menuid).HasName("mstmenus_pkey");

            entity.ToTable("mstmenus");

            entity.Property(e => e.Menuid).HasColumnName("menuid");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_DATE")
                .HasColumnName("createdat");
            entity.Property(e => e.Createdby).HasColumnName("createdby");
            entity.Property(e => e.Displayorder).HasColumnName("displayorder");
            entity.Property(e => e.Isactive)
                .HasDefaultValue(true)
                .HasColumnName("isactive");
            entity.Property(e => e.Menuicon)
                .HasMaxLength(100)
                .HasColumnName("menuicon");
            entity.Property(e => e.Menuname)
                .HasMaxLength(100)
                .HasColumnName("menuname");
            entity.Property(e => e.Menuurl)
                .HasMaxLength(255)
                .HasColumnName("menuurl");
            entity.Property(e => e.Parentmenuid).HasColumnName("parentmenuid");
            entity.Property(e => e.Updatedat).HasColumnName("updatedat");
            entity.Property(e => e.Updatedby).HasColumnName("updatedby");

            entity.HasOne(d => d.Parentmenu).WithMany(p => p.InverseParentmenu)
                .HasForeignKey(d => d.Parentmenuid)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("mstmenus_parentmenuid_fkey");
        });

        modelBuilder.Entity<Mstorganizationstructure>(entity =>
        {
            entity.HasKey(e => e.Centreid).HasName("mstorganizationstructure_pkey");

            entity.ToTable("mstorganizationstructure");

            entity.Property(e => e.Centreid)
                .HasMaxLength(50)
                .HasColumnName("centreid");
            entity.Property(e => e.Blockid).HasColumnName("blockid");
            entity.Property(e => e.Centercapacity).HasColumnName("centercapacity");
            entity.Property(e => e.Centrelocationtypeid)
                .HasMaxLength(50)
                .HasColumnName("centrelocationtypeid");
            entity.Property(e => e.Centrename)
                .HasMaxLength(150)
                .HasColumnName("centrename");
            entity.Property(e => e.Centrestatue)
                .HasDefaultValue(true)
                .HasColumnName("centrestatue");
            entity.Property(e => e.Centretype)
                .HasMaxLength(50)
                .HasColumnName("centretype");
            entity.Property(e => e.Createdby).HasColumnName("createdby");
            entity.Property(e => e.Createddate).HasColumnName("createddate");
            entity.Property(e => e.Districtid).HasColumnName("districtid");
            entity.Property(e => e.Gpid).HasColumnName("gpid");
            entity.Property(e => e.Lastupdateddate).HasColumnName("lastupdateddate");
            entity.Property(e => e.Partnerid).HasColumnName("partnerid");
            entity.Property(e => e.Setting)
                .HasMaxLength(50)
                .HasColumnName("setting");
            entity.Property(e => e.Stateid).HasColumnName("stateid");
            entity.Property(e => e.Subsetting)
                .HasMaxLength(50)
                .HasColumnName("subsetting");
            entity.Property(e => e.Updatedby).HasColumnName("updatedby");
            entity.Property(e => e.Villageid).HasColumnName("villageid");
        });

        modelBuilder.Entity<Mstrole>(entity =>
        {
            entity.HasKey(e => e.Roleid).HasName("mstroles_pkey");

            entity.ToTable("mstroles");

            entity.Property(e => e.Roleid).HasColumnName("roleid");
            entity.Property(e => e.Isactive)
                .HasDefaultValue(true)
                .HasColumnName("isactive");
            entity.Property(e => e.Rolename)
                .HasMaxLength(50)
                .HasColumnName("rolename");
        });

        modelBuilder.Entity<Tblpendingregistrationid>(entity =>
        {
            entity.HasKey(e => e.Pendingregistrationid).HasName("tblpendingregistrationid_pkey");

            entity.ToTable("tblpendingregistrationid");

            entity.Property(e => e.Pendingregistrationid).HasColumnName("pendingregistrationid");
            entity.Property(e => e.Createdat).HasColumnName("createdat");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .HasColumnName("email");
            entity.Property(e => e.Mobilenumber)
                .HasMaxLength(20)
                .HasColumnName("mobilenumber");
            entity.Property(e => e.Otpemail).HasColumnName("otpemail");
            entity.Property(e => e.Otpmobile).HasColumnName("otpmobile");
            entity.Property(e => e.Passwordhash)
                .HasMaxLength(255)
                .HasColumnName("passwordhash");
            entity.Property(e => e.Salt)
                .HasMaxLength(255)
                .HasColumnName("salt");
            entity.Property(e => e.Username)
                .HasMaxLength(100)
                .HasColumnName("username");
        });

        modelBuilder.Entity<Tblrolemenu>(entity =>
        {
            entity.HasKey(e => e.Rolemenuid).HasName("tblrolemenus_pkey");

            entity.ToTable("tblrolemenus");

            entity.Property(e => e.Rolemenuid).HasColumnName("rolemenuid");
            entity.Property(e => e.Cancreate)
                .HasDefaultValue(false)
                .HasColumnName("cancreate");
            entity.Property(e => e.Candelete)
                .HasDefaultValue(false)
                .HasColumnName("candelete");
            entity.Property(e => e.Canedit)
                .HasDefaultValue(false)
                .HasColumnName("canedit");
            entity.Property(e => e.Canview)
                .HasDefaultValue(false)
                .HasColumnName("canview");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_DATE")
                .HasColumnName("createdat");
            entity.Property(e => e.Createdby).HasColumnName("createdby");
            entity.Property(e => e.Menuid).HasColumnName("menuid");
            entity.Property(e => e.Roleid).HasColumnName("roleid");
            entity.Property(e => e.Updatedat).HasColumnName("updatedat");
            entity.Property(e => e.Updatedby).HasColumnName("updatedby");

            entity.HasOne(d => d.Menu).WithMany(p => p.Tblrolemenus)
                .HasForeignKey(d => d.Menuid)
                .HasConstraintName("tblrolemenus_menuid_fkey");

            entity.HasOne(d => d.Role).WithMany(p => p.Tblrolemenus)
                .HasForeignKey(d => d.Roleid)
                .HasConstraintName("tblrolemenus_roleid_fkey");
        });

        modelBuilder.Entity<Tbluser>(entity =>
        {
            entity.HasKey(e => e.Userid).HasName("tblusers_pkey");

            entity.ToTable("tblusers");

            entity.Property(e => e.Userid).HasColumnName("userid");
            entity.Property(e => e.Createdat).HasColumnName("createdat");
            entity.Property(e => e.Createdby).HasColumnName("createdby");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .HasColumnName("email");
            entity.Property(e => e.Isactive)
                .HasDefaultValue(true)
                .HasColumnName("isactive");
            entity.Property(e => e.Isemailverified)
                .HasDefaultValue(false)
                .HasColumnName("isemailverified");
            entity.Property(e => e.Isloggedin)
                .HasDefaultValue(false)
                .HasColumnName("isloggedin");
            entity.Property(e => e.Ismobileverified)
                .HasDefaultValue(false)
                .HasColumnName("ismobileverified");
            entity.Property(e => e.Isotpused)
                .HasDefaultValue(false)
                .HasColumnName("isotpused");
            entity.Property(e => e.Lastlogindate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("lastlogindate");
            entity.Property(e => e.Mobilenumber)
                .HasMaxLength(20)
                .HasColumnName("mobilenumber");
            entity.Property(e => e.Numberoflogin)
                .HasDefaultValueSql("0")
                .HasColumnName("numberoflogin");
            entity.Property(e => e.Otpemail).HasColumnName("otpemail");
            entity.Property(e => e.Otpmobile).HasColumnName("otpmobile");
            entity.Property(e => e.Partnerid).HasColumnName("partnerid");
            entity.Property(e => e.Passwordhash)
                .HasMaxLength(255)
                .HasColumnName("passwordhash");
            entity.Property(e => e.Passwordresetdate).HasColumnName("passwordresetdate");
            entity.Property(e => e.Roleid).HasColumnName("roleid");
            entity.Property(e => e.Salt)
                .HasMaxLength(255)
                .HasColumnName("salt");
            entity.Property(e => e.Updatedat).HasColumnName("updatedat");
            entity.Property(e => e.Updatedby).HasColumnName("updatedby");
            entity.Property(e => e.Username)
                .HasMaxLength(100)
                .HasColumnName("username");
            entity.Property(e => e.Wrongloginattempts)
                .HasDefaultValueSql("0")
                .HasColumnName("wrongloginattempts");
        });

        modelBuilder.Entity<Tblusersgeography>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tblusersgeography");

            entity.Property(e => e.Blockid).HasColumnName("blockid");
            entity.Property(e => e.Centerid).HasColumnName("centerid");
            entity.Property(e => e.Createdat).HasColumnName("createdat");
            entity.Property(e => e.Createdby).HasColumnName("createdby");
            entity.Property(e => e.Districtid).HasColumnName("districtid");
            entity.Property(e => e.Gpid).HasColumnName("gpid");
            entity.Property(e => e.Isactive)
                .HasDefaultValue(true)
                .HasColumnName("isactive");
            entity.Property(e => e.Stateid).HasColumnName("stateid");
            entity.Property(e => e.Updatedat).HasColumnName("updatedat");
            entity.Property(e => e.Updatedby).HasColumnName("updatedby");
            entity.Property(e => e.Userid).HasColumnName("userid");
            entity.Property(e => e.Villageid).HasColumnName("villageid");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
