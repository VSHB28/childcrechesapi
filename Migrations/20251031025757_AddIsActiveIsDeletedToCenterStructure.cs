using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ChildCreches.Migrations
{
    /// <inheritdoc />
    public partial class AddIsActiveIsDeletedToCenterStructure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:pgagent.pgagent", ",,");

            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: true),
                    Action = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    PayloadJson = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "now()"),
                    TableName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    RecordId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    IpAddress = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: true),
                    UserAgent = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("AuditLogs_pkey", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "childRegistrationAdmission",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false),
                    childId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    childTrakingID = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    centreId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    respondentName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    respondentRelation = table.Column<int>(type: "integer", nullable: true),
                    admissionDate = table.Column<DateOnly>(type: "date", nullable: true),
                    childName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    fatherName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    motherName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    childRegisterNo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    childSex = table.Column<int>(type: "integer", nullable: true),
                    childDob = table.Column<DateOnly>(type: "date", nullable: true),
                    dobSource = table.Column<int>(type: "integer", nullable: true),
                    vaccinationCard = table.Column<bool>(type: "boolean", nullable: true),
                    immunizationsReceived = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    birthStateId = table.Column<int>(type: "integer", nullable: true),
                    birthDistrictId = table.Column<int>(type: "integer", nullable: true),
                    childReligion = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    ageMonths = table.Column<int>(type: "integer", nullable: true),
                    admissionCategory = table.Column<int>(type: "integer", nullable: true),
                    isAnganwadiRegistered = table.Column<bool>(type: "boolean", nullable: true),
                    hasDisability = table.Column<bool>(type: "boolean", nullable: true),
                    disabilityTypes = table.Column<int>(type: "integer", nullable: true),
                    hasChronicIllness = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    isChronicIllnessDetails = table.Column<bool>(type: "boolean", nullable: true),
                    chronicIllnessDetails = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    treatmentLocation = table.Column<int>(type: "integer", nullable: true),
                    isMesurmentTaken = table.Column<bool>(type: "boolean", nullable: true),
                    mesurmentEquipmentId = table.Column<int>(type: "integer", nullable: true),
                    heightCm = table.Column<double>(type: "double precision", nullable: true),
                    weightKg = table.Column<double>(type: "double precision", nullable: true),
                    nutritionCategory = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    weightForAgeCat = table.Column<int>(type: "integer", nullable: true),
                    weightForAgeZscore = table.Column<double>(type: "double precision", nullable: true),
                    weightForHeightCat = table.Column<int>(type: "integer", nullable: true),
                    weightForHeightZscore = table.Column<double>(type: "double precision", nullable: true),
                    heightForAgeCat = table.Column<int>(type: "integer", nullable: true),
                    heightForAgeZscore = table.Column<double>(type: "double precision", nullable: true),
                    birthOrder = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    youngerSiblingAge = table.Column<int>(type: "integer", nullable: true),
                    youngerSiblingPresent = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    siblingMortality = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    earlyFoodGiven = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    continuedBreastfeeding = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    firstSolidFoodAge = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    mealsLast24h = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    currentDietItems = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    exclusiveBreastfeeding = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    socialGroup = table.Column<int>(type: "integer", nullable: true),
                    fatherContact = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    fatherEducation = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    fatherOccupation = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    fatherLaborCard = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    motherContact = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    motherEducation = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    motherOccupation = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    motherLaborCard = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    nativeStateId = table.Column<int>(type: "integer", nullable: true),
                    nativeDistrictId = table.Column<int>(type: "integer", nullable: true),
                    homeLanguage = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    caregiverDuringWork = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    emergencyContact = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    createdAt = table.Column<DateOnly>(type: "date", nullable: true),
                    createdBy = table.Column<int>(type: "integer", nullable: true),
                    lastUpdatedDate = table.Column<DateOnly>(type: "date", nullable: true),
                    updatedBy = table.Column<int>(type: "integer", nullable: true),
                    centreStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    household_guid = table.Column<string>(type: "text", nullable: true),
                    child_guid = table.Column<string>(type: "text", nullable: true),
                    EnrollmentDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    mortalitydate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    ismortality = table.Column<bool>(type: "boolean", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__childReg__3213E83F8AAFAA1F", x => x.id);
                    table.UniqueConstraint("AK_childRegistrationAdmission_childId", x => x.childId);
                });

            migrationBuilder.CreateTable(
                name: "locationStates",
                columns: table => new
                {
                    StateId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    StateName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    StateCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("locationStates_pkey", x => x.StateId);
                });

            migrationBuilder.CreateTable(
                name: "mstflag",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    FlagName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "now()"),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("mstflag_pkey", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "mstMenus",
                columns: table => new
                {
                    menu_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    menu_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    menu_url = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    menu_icon = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    display_order = table.Column<int>(type: "integer", nullable: true),
                    parent_menu_id = table.Column<int>(type: "integer", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: true),
                    createdAt = table.Column<DateOnly>(type: "date", nullable: true),
                    createdby = table.Column<decimal>(type: "numeric(18)", precision: 18, nullable: true),
                    updatedAt = table.Column<DateOnly>(type: "date", nullable: true),
                    updatedBy = table.Column<decimal>(type: "numeric(18)", precision: 18, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__mstMenus__4CA0FADCAB915AAF", x => x.menu_id);
                });

            migrationBuilder.CreateTable(
                name: "mstMobileMenus",
                columns: table => new
                {
                    Valueid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    MenuId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MenuName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    MenuUrl = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    MenuIcon = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: true),
                    ParentMenuId = table.Column<int>(type: "integer", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: true),
                    languageId = table.Column<int>(type: "integer", nullable: true, defaultValue: 1)
                },
                constraints: table =>
                {
                    table.PrimaryKey("mstmobilemenus_pk", x => x.Valueid);
                });

            migrationBuilder.CreateTable(
                name: "mstRoles",
                columns: table => new
                {
                    roleId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    roleName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    isActive = table.Column<bool>(type: "boolean", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__mstRoles__CD98462AAF038023", x => x.roleId);
                });

            migrationBuilder.CreateTable(
                name: "OtpCaches",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EmailOrPhone = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    IsUsed = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "now()"),
                    Purpose = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    UserId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("OtpCaches_pkey", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblChildCategories",
                columns: table => new
                {
                    categoriesId = table.Column<int>(type: "integer", nullable: false),
                    categories = table.Column<int>(type: "integer", nullable: true),
                    description = table.Column<DateOnly>(type: "date", nullable: true),
                    ageFrom = table.Column<bool>(type: "boolean", nullable: true),
                    ageTo = table.Column<bool>(type: "boolean", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblChild__52A9713880C2483E", x => x.categoriesId);
                });

            migrationBuilder.CreateTable(
                name: "tblHouseholdRegistration",
                columns: table => new
                {
                    HouseholdId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    RespondentName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    RespondentGender = table.Column<int>(type: "integer", nullable: false),
                    RespondentAge = table.Column<int>(type: "integer", nullable: false),
                    HouseholdHeadName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: true),
                    Religion = table.Column<int>(type: "integer", nullable: true),
                    OtherReligion = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    SocialCategory = table.Column<int>(type: "integer", nullable: true),
                    IsPvtg = table.Column<int>(type: "integer", nullable: true),
                    PvtgName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    PrimaryOccupation = table.Column<int>(type: "integer", nullable: true),
                    Remarks = table.Column<string>(type: "text", nullable: true),
                    IsMigrantWorker = table.Column<int>(type: "integer", nullable: true),
                    MigrantWorkersCount = table.Column<int>(type: "integer", nullable: true),
                    MigrantMonthsAway = table.Column<int>(type: "integer", nullable: true),
                    MigrateEveryYear = table.Column<int>(type: "integer", nullable: true),
                    NativeStateId = table.Column<int>(type: "integer", nullable: true),
                    NativeDistrictId = table.Column<int>(type: "integer", nullable: true),
                    MigratedFromVillage = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    ChildrenUnder3 = table.Column<int>(type: "integer", nullable: true, defaultValue: 0),
                    Children3to6 = table.Column<int>(type: "integer", nullable: true, defaultValue: 0),
                    Children6to18 = table.Column<int>(type: "integer", nullable: true, defaultValue: 0),
                    AdultsAbove18 = table.Column<int>(type: "integer", nullable: true, defaultValue: 1),
                    PregnantWomen = table.Column<int>(type: "integer", nullable: true, defaultValue: 0),
                    StateId = table.Column<int>(type: "integer", nullable: true),
                    DistrictId = table.Column<int>(type: "integer", nullable: true),
                    BlockId = table.Column<int>(type: "integer", nullable: true),
                    GramPanchayat = table.Column<int>(type: "integer", nullable: true),
                    Village = table.Column<int>(type: "integer", nullable: true),
                    Ward = table.Column<int>(type: "integer", nullable: true),
                    Address = table.Column<string>(type: "text", nullable: true),
                    Pincode = table.Column<int>(type: "integer", nullable: true),
                    VisitDate = table.Column<DateOnly>(type: "date", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: true, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: true, defaultValue: false),
                    householdguid = table.Column<string>(type: "text", nullable: true),
                    hhcode = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("tblHouseholdRegistration_pkey", x => x.HouseholdId);
                });

            migrationBuilder.CreateTable(
                name: "tblImmunizationList",
                columns: table => new
                {
                    vaccinationId = table.Column<int>(type: "integer", nullable: false),
                    vaccinationName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    dueAge = table.Column<DateOnly>(type: "date", nullable: true),
                    siteOfVaccination = table.Column<DateOnly>(type: "date", nullable: true),
                    catageory = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblImmun__BF4AE609EDBE777F", x => x.vaccinationId);
                });

            migrationBuilder.CreateTable(
                name: "tbllabelMaster",
                columns: table => new
                {
                    labelMasterId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    lblKey = table.Column<string>(type: "text", nullable: false),
                    lblText = table.Column<string>(type: "text", nullable: false),
                    Icon = table.Column<string>(type: "text", nullable: true),
                    ScreenID = table.Column<int>(type: "integer", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("tbllabelMaster_pkey", x => x.labelMasterId);
                });

            migrationBuilder.CreateTable(
                name: "tblPatnerOrganitation",
                columns: table => new
                {
                    patnerId = table.Column<int>(type: "integer", nullable: false),
                    patnerCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    patnerName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    patnerType = table.Column<int>(type: "integer", nullable: true),
                    email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    mobileNumber = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    isActive = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    createdDate = table.Column<DateOnly>(type: "date", nullable: true),
                    createdBy = table.Column<int>(type: "integer", nullable: true),
                    lastUpdatedDate = table.Column<DateOnly>(type: "date", nullable: true),
                    updatedBy = table.Column<int>(type: "integer", nullable: true),
                    centreStatus = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblPatne__FB49628ADE255DFF", x => x.patnerId);
                });

            migrationBuilder.CreateTable(
                name: "tblPendingRegistration",
                columns: table => new
                {
                    pendingRegistrationId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    userName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    mobileNumber = table.Column<long>(type: "bigint", nullable: true),
                    passwordHash = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    salt = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    otpEmail = table.Column<int>(type: "integer", nullable: true),
                    otpMobile = table.Column<int>(type: "integer", nullable: true),
                    createdAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("tblPendingRegistration_pkey", x => x.pendingRegistrationId);
                });

            migrationBuilder.CreateTable(
                name: "tblusermastercache",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    CachedJson = table.Column<string>(type: "jsonb", nullable: false),
                    CachedSizeMb = table.Column<decimal>(type: "numeric", nullable: true, computedColumnSql: "((octet_length((\"CachedJson\")::text))::numeric / 1048576.0)", stored: true),
                    CreatedOn = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "now()"),
                    UpdatedOn = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "now()"),
                    IsRefreshing = table.Column<bool>(type: "boolean", nullable: true, defaultValue: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: true, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("tblusermastercache_pkey", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblUsers",
                columns: table => new
                {
                    userId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    patnerId = table.Column<int>(type: "integer", nullable: true),
                    roleId = table.Column<int>(type: "integer", nullable: true),
                    userName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    isEmailVerified = table.Column<bool>(type: "boolean", nullable: true),
                    mobileNumber = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    isMobileVerfied = table.Column<bool>(type: "boolean", nullable: true),
                    otpEmail = table.Column<int>(type: "integer", nullable: true),
                    otpMobile = table.Column<int>(type: "integer", nullable: true),
                    passwordHash = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    salt = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    isActive = table.Column<bool>(type: "boolean", nullable: true),
                    isOtpUsed = table.Column<bool>(type: "boolean", nullable: true),
                    isloggedin = table.Column<bool>(type: "boolean", nullable: true),
                    passwordResetDate = table.Column<DateOnly>(type: "date", nullable: true),
                    lastLogInDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    numberOflogin = table.Column<int>(type: "integer", nullable: true),
                    wrongloginAttempts = table.Column<int>(type: "integer", nullable: true),
                    createdAt = table.Column<DateOnly>(type: "date", nullable: true),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updatedAt = table.Column<DateOnly>(type: "date", nullable: true),
                    updatedBy = table.Column<int>(type: "integer", nullable: true),
                    refreshtoken = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    tokenexpirydate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    isrevoked = table.Column<bool>(type: "boolean", nullable: true, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("tblUsers_pkey", x => x.userId);
                });

            migrationBuilder.CreateTable(
                name: "tblChildAttendanceDaily",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false),
                    attendanceDate = table.Column<DateOnly>(type: "date", nullable: false),
                    centreId = table.Column<int>(type: "integer", nullable: true),
                    centreName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    childId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    morningAttendance = table.Column<bool>(type: "boolean", nullable: true),
                    afternoonAttendance = table.Column<bool>(type: "boolean", nullable: true),
                    attendanceStatus = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    reasonForAbsence = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    subReasonForAbsence = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    absenceRemarks = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    markedBy = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    verifiedBy = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    createdDate = table.Column<DateOnly>(type: "date", nullable: false),
                    createdBy = table.Column<int>(type: "integer", nullable: false),
                    lastUpdatedDate = table.Column<DateOnly>(type: "date", nullable: true),
                    updatedBy = table.Column<int>(type: "integer", nullable: true),
                    centreStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblChild__3213E83F303C4C3A", x => x.id);
                    table.ForeignKey(
                        name: "FK__tblChildA__child__1F98B2C1",
                        column: x => x.childId,
                        principalTable: "childRegistrationAdmission",
                        principalColumn: "childId");
                });

            migrationBuilder.CreateTable(
                name: "tblChildAttendanceMonthly",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false),
                    yearId = table.Column<int>(type: "integer", nullable: false),
                    monthId = table.Column<int>(type: "integer", nullable: false),
                    childId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    attendanceS = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    attendanceJSON = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    createdDate = table.Column<DateOnly>(type: "date", nullable: false),
                    createdBy = table.Column<int>(type: "integer", nullable: false),
                    lastUpdatedDate = table.Column<DateOnly>(type: "date", nullable: true),
                    updatedBy = table.Column<int>(type: "integer", nullable: true),
                    centreStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblChild__3213E83F826A7815", x => x.id);
                    table.ForeignKey(
                        name: "FK__tblChildA__child__42E1EEFE",
                        column: x => x.childId,
                        principalTable: "childRegistrationAdmission",
                        principalColumn: "childId");
                });

            migrationBuilder.CreateTable(
                name: "tblGrowthMonitoringDaily",
                columns: table => new
                {
                    monitoringId = table.Column<int>(type: "integer", nullable: false),
                    childId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    date = table.Column<DateOnly>(type: "date", nullable: true),
                    weight = table.Column<double>(type: "double precision", nullable: true),
                    height = table.Column<double>(type: "double precision", nullable: true),
                    weightForAgeCat = table.Column<int>(type: "integer", nullable: true),
                    weightForAgeZscore = table.Column<double>(type: "double precision", nullable: true),
                    weightForHeightCat = table.Column<int>(type: "integer", nullable: true),
                    weightForHeightZscore = table.Column<double>(type: "double precision", nullable: true),
                    heightForAgeCat = table.Column<int>(type: "integer", nullable: true),
                    heightForAgeZscore = table.Column<double>(type: "double precision", nullable: true),
                    createdDate = table.Column<DateOnly>(type: "date", nullable: true),
                    createdBy = table.Column<int>(type: "integer", nullable: true),
                    lastUpdatedDate = table.Column<DateOnly>(type: "date", nullable: true),
                    updatedBy = table.Column<int>(type: "integer", nullable: true),
                    centreStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblGrowt__8EFD2BE2477A9A22", x => x.monitoringId);
                    table.ForeignKey(
                        name: "FK__tblGrowth__child__7EF6D905",
                        column: x => x.childId,
                        principalTable: "childRegistrationAdmission",
                        principalColumn: "childId");
                });

            migrationBuilder.CreateTable(
                name: "tblNutritionTrackingDaily",
                columns: table => new
                {
                    monitoringId = table.Column<int>(type: "integer", nullable: false),
                    childId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    date = table.Column<DateOnly>(type: "date", nullable: true),
                    morningDietId = table.Column<int>(type: "integer", nullable: true),
                    morningExtraDietId = table.Column<int>(type: "integer", nullable: true),
                    afternoonDietId = table.Column<int>(type: "integer", nullable: true),
                    afternoonExtraDietId = table.Column<int>(type: "integer", nullable: true),
                    eveningDietId = table.Column<int>(type: "integer", nullable: true),
                    eveningExtraDietId = table.Column<int>(type: "integer", nullable: true),
                    createdDate = table.Column<DateOnly>(type: "date", nullable: true),
                    createdBy = table.Column<int>(type: "integer", nullable: true),
                    lastUpdatedDate = table.Column<DateOnly>(type: "date", nullable: true),
                    updatedBy = table.Column<int>(type: "integer", nullable: true),
                    centreStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblNutri__8EFD2BE29491950F", x => x.monitoringId);
                    table.ForeignKey(
                        name: "FK__tblNutrit__child__55F4C372",
                        column: x => x.childId,
                        principalTable: "childRegistrationAdmission",
                        principalColumn: "childId");
                });

            migrationBuilder.CreateTable(
                name: "tblNutritionTrackingMonthly",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false),
                    yearId = table.Column<int>(type: "integer", nullable: true),
                    monthId = table.Column<int>(type: "integer", nullable: true),
                    childId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    nutritionS = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    nutritionJSON = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    extraNutritionS = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    extraNutritionJSON = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    createdDate = table.Column<DateOnly>(type: "date", nullable: true),
                    createdBy = table.Column<int>(type: "integer", nullable: true),
                    lastUpdatedDate = table.Column<DateOnly>(type: "date", nullable: true),
                    updatedBy = table.Column<int>(type: "integer", nullable: true),
                    centreStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblNutri__3213E83F3D69710E", x => x.id);
                    table.ForeignKey(
                        name: "FK__tblNutrit__child__69FBBC1F",
                        column: x => x.childId,
                        principalTable: "childRegistrationAdmission",
                        principalColumn: "childId");
                });

            migrationBuilder.CreateTable(
                name: "locationDistricts",
                columns: table => new
                {
                    DistrictId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    StateId = table.Column<int>(type: "integer", nullable: true),
                    DistrictName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    DistrictCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("locationDistricts_pkey", x => x.DistrictId);
                    table.ForeignKey(
                        name: "locationDistricts_StateId_fkey",
                        column: x => x.StateId,
                        principalTable: "locationStates",
                        principalColumn: "StateId");
                });

            migrationBuilder.CreateTable(
                name: "locationStates_ML",
                columns: table => new
                {
                    StateTranslationId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    StateName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    LanguageCode = table.Column<int>(type: "integer", nullable: true),
                    StateId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("locationStates_ML_pkey", x => x.StateTranslationId);
                    table.ForeignKey(
                        name: "locationStates_ML_StateId_fkey",
                        column: x => x.StateId,
                        principalTable: "locationStates",
                        principalColumn: "StateId");
                });

            migrationBuilder.CreateTable(
                name: "FlagValues",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    ValueId = table.Column<int>(type: "integer", nullable: false),
                    Value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    FlagId = table.Column<int>(type: "integer", nullable: false),
                    Sequence = table.Column<int>(type: "integer", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "now()"),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    Icon = table.Column<string>(type: "text", nullable: true),
                    languageId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("FlagValues_pkey", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FlagValues_mstflag",
                        column: x => x.FlagId,
                        principalTable: "mstflag",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblRoleMenus",
                columns: table => new
                {
                    roleMenuId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    roleId = table.Column<int>(type: "integer", nullable: true),
                    menuId = table.Column<int>(type: "integer", nullable: true),
                    canView = table.Column<bool>(type: "boolean", nullable: true),
                    canCreate = table.Column<bool>(type: "boolean", nullable: true),
                    canEdit = table.Column<bool>(type: "boolean", nullable: true),
                    canDelete = table.Column<bool>(type: "boolean", nullable: true),
                    createdAt = table.Column<DateOnly>(type: "date", nullable: true),
                    createdby = table.Column<decimal>(type: "numeric(18)", precision: 18, nullable: true),
                    updatedAt = table.Column<DateOnly>(type: "date", nullable: true),
                    updatedBy = table.Column<decimal>(type: "numeric(18)", precision: 18, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblRoleM__4E3921ECDDED8B79", x => x.roleMenuId);
                    table.ForeignKey(
                        name: "FK__tblRoleMe__menuI__571DF1D5",
                        column: x => x.menuId,
                        principalTable: "mstMenus",
                        principalColumn: "menu_id");
                    table.ForeignKey(
                        name: "FK__tblRoleMe__roleI__5629CD9C",
                        column: x => x.roleId,
                        principalTable: "mstRoles",
                        principalColumn: "roleId");
                });

            migrationBuilder.CreateTable(
                name: "tblChildTransfer",
                columns: table => new
                {
                    childTrackingId = table.Column<int>(type: "integer", nullable: false),
                    childId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    childTrakingID = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    currentCategory = table.Column<int>(type: "integer", nullable: true),
                    newCategory = table.Column<int>(type: "integer", nullable: true),
                    transferDate = table.Column<DateOnly>(type: "date", nullable: true),
                    currentCenterId = table.Column<int>(type: "integer", nullable: true),
                    newCenterId = table.Column<int>(type: "integer", nullable: true),
                    createdDate = table.Column<DateOnly>(type: "date", nullable: true),
                    createdBy = table.Column<int>(type: "integer", nullable: true),
                    lastUpdatedDate = table.Column<DateOnly>(type: "date", nullable: true),
                    updatedBy = table.Column<int>(type: "integer", nullable: true),
                    centreStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblChild__37161B471DA4EA08", x => x.childTrackingId);
                    table.ForeignKey(
                        name: "FK__tblChildT__child__1AD3FDA4",
                        column: x => x.childId,
                        principalTable: "childRegistrationAdmission",
                        principalColumn: "childId");
                    table.ForeignKey(
                        name: "FK__tblChildT__curre__1DB06A4F",
                        column: x => x.currentCategory,
                        principalTable: "tblChildCategories",
                        principalColumn: "categoriesId");
                    table.ForeignKey(
                        name: "FK__tblChildT__newCa__1EA48E88",
                        column: x => x.newCategory,
                        principalTable: "tblChildCategories",
                        principalColumn: "categoriesId");
                });

            migrationBuilder.CreateTable(
                name: "tblChildImmunization",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false),
                    childId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    vaccinationId = table.Column<int>(type: "integer", nullable: true),
                    vaccinationGiven = table.Column<bool>(type: "boolean", nullable: true),
                    source = table.Column<int>(type: "integer", nullable: true),
                    vaccinationDate = table.Column<DateOnly>(type: "date", nullable: true),
                    catageory = table.Column<int>(type: "integer", nullable: true),
                    createdDate = table.Column<DateOnly>(type: "date", nullable: true),
                    createdBy = table.Column<int>(type: "integer", nullable: true),
                    lastUpdatedDate = table.Column<DateOnly>(type: "date", nullable: true),
                    updatedBy = table.Column<int>(type: "integer", nullable: true),
                    centreStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblChild__3213E83F938C8F73", x => x.id);
                    table.ForeignKey(
                        name: "FK__tblChildI__child__7FEAFD3E",
                        column: x => x.childId,
                        principalTable: "childRegistrationAdmission",
                        principalColumn: "childId");
                    table.ForeignKey(
                        name: "FK__tblChildI__vacci__00DF2177",
                        column: x => x.vaccinationId,
                        principalTable: "tblImmunizationList",
                        principalColumn: "vaccinationId");
                });

            migrationBuilder.CreateTable(
                name: "tbllabel",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "nextval('tbllabel_id_seq'::regclass)"),
                    labelMasterId = table.Column<int>(type: "integer", nullable: false),
                    lblKey = table.Column<string>(type: "text", nullable: false),
                    labelValue = table.Column<string>(type: "text", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    languageId = table.Column<int>(type: "integer", nullable: false),
                    Icon = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("tbllabel_pkey", x => x.Id);
                    table.ForeignKey(
                        name: "tbllabel_tbllabelmaster_fk",
                        column: x => x.labelMasterId,
                        principalTable: "tbllabelMaster",
                        principalColumn: "labelMasterId");
                });

            migrationBuilder.CreateTable(
                name: "locationBlocks",
                columns: table => new
                {
                    BlockId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BlockName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    BlockCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: true),
                    RegionId = table.Column<int>(type: "integer", nullable: true),
                    DistrictId = table.Column<int>(type: "integer", nullable: true),
                    StateId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("locationBlocks_pkey", x => x.BlockId);
                    table.ForeignKey(
                        name: "locationBlocks_DistrictId_fkey",
                        column: x => x.DistrictId,
                        principalTable: "locationDistricts",
                        principalColumn: "DistrictId");
                });

            migrationBuilder.CreateTable(
                name: "locationDistricts_ML",
                columns: table => new
                {
                    DistrictTranslationId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DistrictName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    LanguageCode = table.Column<int>(type: "integer", nullable: true),
                    DistrictId = table.Column<int>(type: "integer", nullable: true),
                    StateId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("locationDistricts_ML_pkey", x => x.DistrictTranslationId);
                    table.ForeignKey(
                        name: "locationDistricts_ML_DistrictId_fkey",
                        column: x => x.DistrictId,
                        principalTable: "locationDistricts",
                        principalColumn: "DistrictId");
                    table.ForeignKey(
                        name: "locationDistricts_ML_StateId_fkey",
                        column: x => x.StateId,
                        principalTable: "locationStates",
                        principalColumn: "StateId");
                });

            migrationBuilder.CreateTable(
                name: "locationBlocks_ML",
                columns: table => new
                {
                    BlockTranslationId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BlockName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    LanguageCode = table.Column<int>(type: "integer", nullable: true),
                    BlockId = table.Column<int>(type: "integer", nullable: true),
                    DistrictId = table.Column<int>(type: "integer", nullable: true),
                    StateId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("locationBlocks_ML_pkey", x => x.BlockTranslationId);
                    table.ForeignKey(
                        name: "locationBlocks_ML_BlockId_fkey",
                        column: x => x.BlockId,
                        principalTable: "locationBlocks",
                        principalColumn: "BlockId");
                    table.ForeignKey(
                        name: "locationBlocks_ML_DistrictId_fkey",
                        column: x => x.DistrictId,
                        principalTable: "locationDistricts",
                        principalColumn: "DistrictId");
                });

            migrationBuilder.CreateTable(
                name: "locationGP",
                columns: table => new
                {
                    GpId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BlockId = table.Column<int>(type: "integer", nullable: true),
                    GpName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    GpCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    PinCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: true),
                    RegionId = table.Column<int>(type: "integer", nullable: true),
                    StateId = table.Column<int>(type: "integer", nullable: true),
                    DistrictId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("locationGP_pkey", x => x.GpId);
                    table.ForeignKey(
                        name: "locationGP_BlockId_fkey",
                        column: x => x.BlockId,
                        principalTable: "locationBlocks",
                        principalColumn: "BlockId");
                });

            migrationBuilder.CreateTable(
                name: "locationGP_ML",
                columns: table => new
                {
                    GpTranslationId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    GpName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    LanguageCode = table.Column<int>(type: "integer", nullable: true),
                    GpId = table.Column<int>(type: "integer", nullable: true),
                    BlockId = table.Column<int>(type: "integer", nullable: true),
                    StateId = table.Column<int>(type: "integer", nullable: true),
                    DistrictId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("locationGP_ML_pkey", x => x.GpTranslationId);
                    table.ForeignKey(
                        name: "locationGP_ML_BlockId_fkey",
                        column: x => x.BlockId,
                        principalTable: "locationBlocks",
                        principalColumn: "BlockId");
                    table.ForeignKey(
                        name: "locationGP_ML_GpId_fkey",
                        column: x => x.GpId,
                        principalTable: "locationGP",
                        principalColumn: "GpId");
                });

            migrationBuilder.CreateTable(
                name: "locationVillage",
                columns: table => new
                {
                    VillageId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    GpId = table.Column<int>(type: "integer", nullable: true),
                    VillageName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    VillageCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    PinCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: true),
                    RegionId = table.Column<int>(type: "integer", nullable: true),
                    StateId = table.Column<int>(type: "integer", nullable: true),
                    DistrictId = table.Column<int>(type: "integer", nullable: true),
                    BlockId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("locationVillage_pkey", x => x.VillageId);
                    table.ForeignKey(
                        name: "locationVillage_GpId_fkey",
                        column: x => x.GpId,
                        principalTable: "locationGP",
                        principalColumn: "GpId");
                });

            migrationBuilder.CreateTable(
                name: "centerStructure",
                columns: table => new
                {
                    centreId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    centreCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    centreName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    partnerId = table.Column<int>(type: "integer", nullable: true),
                    centreRegionId = table.Column<int>(type: "integer", nullable: true),
                    centerModelTypeId = table.Column<int>(type: "integer", nullable: true),
                    stateId = table.Column<int>(type: "integer", nullable: true),
                    districtId = table.Column<int>(type: "integer", nullable: true),
                    blockId = table.Column<int>(type: "integer", nullable: true),
                    gpId = table.Column<int>(type: "integer", nullable: true),
                    villageId = table.Column<int>(type: "integer", nullable: true),
                    centerSetting = table.Column<int>(type: "integer", nullable: true),
                    centerSubSetting = table.Column<int>(type: "integer", nullable: true),
                    centerCapacity = table.Column<int>(type: "integer", nullable: true),
                    createdDate = table.Column<DateOnly>(type: "date", nullable: true),
                    createdBy = table.Column<int>(type: "integer", nullable: true),
                    lastUpdatedDate = table.Column<DateOnly>(type: "date", nullable: true),
                    updatedBy = table.Column<int>(type: "integer", nullable: true),
                    centreStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("centerStructure_pkey", x => x.centreId);
                    table.ForeignKey(
                        name: "FK_centerStructure_locationBlocks_blockId",
                        column: x => x.blockId,
                        principalTable: "locationBlocks",
                        principalColumn: "BlockId");
                    table.ForeignKey(
                        name: "FK_centerStructure_locationDistricts_districtId",
                        column: x => x.districtId,
                        principalTable: "locationDistricts",
                        principalColumn: "DistrictId");
                    table.ForeignKey(
                        name: "FK_centerStructure_locationGP_gpId",
                        column: x => x.gpId,
                        principalTable: "locationGP",
                        principalColumn: "GpId");
                    table.ForeignKey(
                        name: "FK_centerStructure_locationStates_stateId",
                        column: x => x.stateId,
                        principalTable: "locationStates",
                        principalColumn: "StateId");
                    table.ForeignKey(
                        name: "FK_centerStructure_locationVillage_villageId",
                        column: x => x.villageId,
                        principalTable: "locationVillage",
                        principalColumn: "VillageId");
                    table.ForeignKey(
                        name: "FK_centerStructure_partnerId",
                        column: x => x.partnerId,
                        principalTable: "tblPatnerOrganitation",
                        principalColumn: "patnerId",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "locationVillage_ML",
                columns: table => new
                {
                    VillageTranslationId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    VillageName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    LanguageCode = table.Column<int>(type: "integer", nullable: true),
                    VillageId = table.Column<int>(type: "integer", nullable: true),
                    BlockId = table.Column<int>(type: "integer", nullable: true),
                    GpId = table.Column<int>(type: "integer", nullable: true),
                    StateId = table.Column<int>(type: "integer", nullable: true),
                    DistrictId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("locationVillage_ML_pkey", x => x.VillageTranslationId);
                    table.ForeignKey(
                        name: "locationVillage_ML_BlockId_fkey",
                        column: x => x.BlockId,
                        principalTable: "locationBlocks",
                        principalColumn: "BlockId");
                    table.ForeignKey(
                        name: "locationVillage_ML_GpId_fkey",
                        column: x => x.GpId,
                        principalTable: "locationGP",
                        principalColumn: "GpId");
                    table.ForeignKey(
                        name: "locationVillage_ML_VillageId_fkey",
                        column: x => x.VillageId,
                        principalTable: "locationVillage",
                        principalColumn: "VillageId");
                });

            migrationBuilder.CreateTable(
                name: "tblUsersGeography",
                columns: table => new
                {
                    MappingId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: true),
                    StateId = table.Column<int>(type: "integer", nullable: true),
                    DistrictId = table.Column<int>(type: "integer", nullable: true),
                    BlockId = table.Column<int>(type: "integer", nullable: true),
                    GpId = table.Column<int>(type: "integer", nullable: false),
                    VillageId = table.Column<int>(type: "integer", nullable: false),
                    CenterId = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: true),
                    CreatedAt = table.Column<DateOnly>(type: "date", nullable: true),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateOnly>(type: "date", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblUsersGeography", x => x.MappingId);
                    table.ForeignKey(
                        name: "FK_tblUsersGeography_BlockId",
                        column: x => x.BlockId,
                        principalTable: "locationBlocks",
                        principalColumn: "BlockId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_tblUsersGeography_CenterId",
                        column: x => x.CenterId,
                        principalTable: "centerStructure",
                        principalColumn: "centreId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_tblUsersGeography_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "locationDistricts",
                        principalColumn: "DistrictId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_tblUsersGeography_GpId",
                        column: x => x.GpId,
                        principalTable: "locationGP",
                        principalColumn: "GpId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_tblUsersGeography_StateId",
                        column: x => x.StateId,
                        principalTable: "locationStates",
                        principalColumn: "StateId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_tblUsersGeography_UserId",
                        column: x => x.UserId,
                        principalTable: "tblUsers",
                        principalColumn: "userId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_tblUsersGeography_VillageId",
                        column: x => x.VillageId,
                        principalTable: "locationVillage",
                        principalColumn: "VillageId",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_Action",
                table: "AuditLogs",
                column: "Action");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_UserId_CreatedAt",
                table: "AuditLogs",
                columns: new[] { "UserId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_centerStructure_blockId",
                table: "centerStructure",
                column: "blockId");

            migrationBuilder.CreateIndex(
                name: "IX_centerStructure_districtId",
                table: "centerStructure",
                column: "districtId");

            migrationBuilder.CreateIndex(
                name: "IX_centerStructure_gpId",
                table: "centerStructure",
                column: "gpId");

            migrationBuilder.CreateIndex(
                name: "IX_centerStructure_partnerId",
                table: "centerStructure",
                column: "partnerId");

            migrationBuilder.CreateIndex(
                name: "IX_centerStructure_stateId",
                table: "centerStructure",
                column: "stateId");

            migrationBuilder.CreateIndex(
                name: "IX_centerStructure_villageId",
                table: "centerStructure",
                column: "villageId");

            migrationBuilder.CreateIndex(
                name: "AK_childRegistrationAdmission_childId",
                table: "childRegistrationAdmission",
                column: "childId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_childRegistrationAdmission_birthDistrictId",
                table: "childRegistrationAdmission",
                column: "birthDistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_childRegistrationAdmission_birthStateId",
                table: "childRegistrationAdmission",
                column: "birthStateId");

            migrationBuilder.CreateIndex(
                name: "IX_childRegistrationAdmission_nativeDistrictId",
                table: "childRegistrationAdmission",
                column: "nativeDistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_childRegistrationAdmission_nativeStateId",
                table: "childRegistrationAdmission",
                column: "nativeStateId");

            migrationBuilder.CreateIndex(
                name: "UQ_childRegistrationAdmission_childId",
                table: "childRegistrationAdmission",
                column: "childId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FlagValues_FlagId",
                table: "FlagValues",
                column: "FlagId");

            migrationBuilder.CreateIndex(
                name: "IX_locationBlocks_DistrictId",
                table: "locationBlocks",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_locationBlocks_ML_BlockId",
                table: "locationBlocks_ML",
                column: "BlockId");

            migrationBuilder.CreateIndex(
                name: "IX_locationBlocks_ML_DistrictId",
                table: "locationBlocks_ML",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_locationDistricts_StateId",
                table: "locationDistricts",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_locationDistricts_ML_DistrictId",
                table: "locationDistricts_ML",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_locationDistricts_ML_StateId",
                table: "locationDistricts_ML",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_locationGP_BlockId",
                table: "locationGP",
                column: "BlockId");

            migrationBuilder.CreateIndex(
                name: "IX_locationGP_ML_BlockId",
                table: "locationGP_ML",
                column: "BlockId");

            migrationBuilder.CreateIndex(
                name: "IX_locationGP_ML_GpId",
                table: "locationGP_ML",
                column: "GpId");

            migrationBuilder.CreateIndex(
                name: "IX_locationStates_ML_StateId",
                table: "locationStates_ML",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_locationVillage_GpId",
                table: "locationVillage",
                column: "GpId");

            migrationBuilder.CreateIndex(
                name: "IX_locationVillage_ML_BlockId",
                table: "locationVillage_ML",
                column: "BlockId");

            migrationBuilder.CreateIndex(
                name: "IX_locationVillage_ML_GpId",
                table: "locationVillage_ML",
                column: "GpId");

            migrationBuilder.CreateIndex(
                name: "IX_locationVillage_ML_VillageId",
                table: "locationVillage_ML",
                column: "VillageId");

            migrationBuilder.CreateIndex(
                name: "IX_OtpCaches_EmailOrPhone_Purpose_ExpiresAt",
                table: "OtpCaches",
                columns: new[] { "EmailOrPhone", "Purpose", "ExpiresAt" });

            migrationBuilder.CreateIndex(
                name: "IX_tblChildAttendanceDaily_centreId",
                table: "tblChildAttendanceDaily",
                column: "centreId");

            migrationBuilder.CreateIndex(
                name: "IX_tblChildAttendanceDaily_childId",
                table: "tblChildAttendanceDaily",
                column: "childId");

            migrationBuilder.CreateIndex(
                name: "IX_tblChildAttendanceMonthly_childId",
                table: "tblChildAttendanceMonthly",
                column: "childId");

            migrationBuilder.CreateIndex(
                name: "IX_tblChildImmunization_childId",
                table: "tblChildImmunization",
                column: "childId");

            migrationBuilder.CreateIndex(
                name: "IX_tblChildImmunization_vaccinationId",
                table: "tblChildImmunization",
                column: "vaccinationId");

            migrationBuilder.CreateIndex(
                name: "IX_tblChildTransfer_childId",
                table: "tblChildTransfer",
                column: "childId");

            migrationBuilder.CreateIndex(
                name: "IX_tblChildTransfer_currentCategory",
                table: "tblChildTransfer",
                column: "currentCategory");

            migrationBuilder.CreateIndex(
                name: "IX_tblChildTransfer_currentCenterId",
                table: "tblChildTransfer",
                column: "currentCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_tblChildTransfer_newCategory",
                table: "tblChildTransfer",
                column: "newCategory");

            migrationBuilder.CreateIndex(
                name: "IX_tblChildTransfer_newCenterId",
                table: "tblChildTransfer",
                column: "newCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_tblGrowthMonitoringDaily_childId",
                table: "tblGrowthMonitoringDaily",
                column: "childId");

            migrationBuilder.CreateIndex(
                name: "IX_tbllabel_labelMasterId",
                table: "tbllabel",
                column: "labelMasterId");

            migrationBuilder.CreateIndex(
                name: "tbllabelmaster_screenid_unique",
                table: "tbllabelMaster",
                column: "ScreenID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblNutritionTrackingDaily_childId",
                table: "tblNutritionTrackingDaily",
                column: "childId");

            migrationBuilder.CreateIndex(
                name: "IX_tblNutritionTrackingMonthly_childId",
                table: "tblNutritionTrackingMonthly",
                column: "childId");

            migrationBuilder.CreateIndex(
                name: "IX_tblRoleMenus_menuId",
                table: "tblRoleMenus",
                column: "menuId");

            migrationBuilder.CreateIndex(
                name: "IX_tblRoleMenus_roleId",
                table: "tblRoleMenus",
                column: "roleId");

            migrationBuilder.CreateIndex(
                name: "idx_cache_json_gin",
                table: "tblusermastercache",
                column: "CachedJson")
                .Annotation("Npgsql:IndexMethod", "gin")
                .Annotation("Npgsql:IndexOperators", new[] { "jsonb_path_ops" });

            migrationBuilder.CreateIndex(
                name: "IX_tblUsersGeography_blockId",
                table: "tblUsersGeography",
                column: "BlockId");

            migrationBuilder.CreateIndex(
                name: "IX_tblUsersGeography_centerId",
                table: "tblUsersGeography",
                column: "CenterId");

            migrationBuilder.CreateIndex(
                name: "IX_tblUsersGeography_DistrictId",
                table: "tblUsersGeography",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_tblUsersGeography_gpId",
                table: "tblUsersGeography",
                column: "GpId");

            migrationBuilder.CreateIndex(
                name: "IX_tblUsersGeography_stateId",
                table: "tblUsersGeography",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_tblUsersGeography_UserId",
                table: "tblUsersGeography",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_tblUsersGeography_villageId",
                table: "tblUsersGeography",
                column: "VillageId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropTable(
                name: "FlagValues");

            migrationBuilder.DropTable(
                name: "locationBlocks_ML");

            migrationBuilder.DropTable(
                name: "locationDistricts_ML");

            migrationBuilder.DropTable(
                name: "locationGP_ML");

            migrationBuilder.DropTable(
                name: "locationStates_ML");

            migrationBuilder.DropTable(
                name: "locationVillage_ML");

            migrationBuilder.DropTable(
                name: "mstMobileMenus");

            migrationBuilder.DropTable(
                name: "OtpCaches");

            migrationBuilder.DropTable(
                name: "tblChildAttendanceDaily");

            migrationBuilder.DropTable(
                name: "tblChildAttendanceMonthly");

            migrationBuilder.DropTable(
                name: "tblChildImmunization");

            migrationBuilder.DropTable(
                name: "tblChildTransfer");

            migrationBuilder.DropTable(
                name: "tblGrowthMonitoringDaily");

            migrationBuilder.DropTable(
                name: "tblHouseholdRegistration");

            migrationBuilder.DropTable(
                name: "tbllabel");

            migrationBuilder.DropTable(
                name: "tblNutritionTrackingDaily");

            migrationBuilder.DropTable(
                name: "tblNutritionTrackingMonthly");

            migrationBuilder.DropTable(
                name: "tblPendingRegistration");

            migrationBuilder.DropTable(
                name: "tblRoleMenus");

            migrationBuilder.DropTable(
                name: "tblusermastercache");

            migrationBuilder.DropTable(
                name: "tblUsersGeography");

            migrationBuilder.DropTable(
                name: "mstflag");

            migrationBuilder.DropTable(
                name: "tblImmunizationList");

            migrationBuilder.DropTable(
                name: "tblChildCategories");

            migrationBuilder.DropTable(
                name: "tbllabelMaster");

            migrationBuilder.DropTable(
                name: "childRegistrationAdmission");

            migrationBuilder.DropTable(
                name: "mstMenus");

            migrationBuilder.DropTable(
                name: "mstRoles");

            migrationBuilder.DropTable(
                name: "centerStructure");

            migrationBuilder.DropTable(
                name: "tblUsers");

            migrationBuilder.DropTable(
                name: "locationVillage");

            migrationBuilder.DropTable(
                name: "tblPatnerOrganitation");

            migrationBuilder.DropTable(
                name: "locationGP");

            migrationBuilder.DropTable(
                name: "locationBlocks");

            migrationBuilder.DropTable(
                name: "locationDistricts");

            migrationBuilder.DropTable(
                name: "locationStates");
        }
    }
}
