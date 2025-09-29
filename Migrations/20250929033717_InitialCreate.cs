using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ChildAppBRD.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LocationStates",
                columns: table => new
                {
                    StateId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    StateName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    StateCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__location__A667B9E173E60670", x => x.StateId);
                });

            migrationBuilder.CreateTable(
                name: "MstMenus",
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
                    CreatedAt = table.Column<DateOnly>(type: "date", nullable: true),
                    CreatedBy = table.Column<decimal>(type: "numeric(18)", precision: 18, nullable: true),
                    UpdatedAt = table.Column<DateOnly>(type: "date", nullable: true),
                    UpdatedBy = table.Column<decimal>(type: "numeric(18)", precision: 18, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__MstMenus__4CA0FADCAB915AAF", x => x.menu_id);
                });

            migrationBuilder.CreateTable(
                name: "MstRoles",
                columns: table => new
                {
                    RoleId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RoleName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__MstRoles__CD98462AAF038023", x => x.RoleId);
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
                name: "tblPatnerOrganitation",
                columns: table => new
                {
                    patnerId = table.Column<int>(type: "integer", nullable: false),
                    patnerCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    patnerName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    patnerType = table.Column<int>(type: "integer", nullable: true),
                    email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    MobileNumber = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    IsActive = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    createdDate = table.Column<DateOnly>(type: "date", nullable: true),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    lastUpdatedDate = table.Column<DateOnly>(type: "date", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    centreStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblPatne__FB49628ADE255DFF", x => x.patnerId);
                });

            migrationBuilder.CreateTable(
                name: "TblPendingRegistrationId",
                columns: table => new
                {
                    PendingRegistrationId = table.Column<int>(type: "integer", nullable: false),
                    UserName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    MobileNumber = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    PasswordHash = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    salt = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    OtpEmail = table.Column<int>(type: "integer", nullable: true),
                    OtpMobile = table.Column<int>(type: "integer", nullable: true),
                    CreatedAt = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblPendi__495CBCEE4B1E9976", x => x.PendingRegistrationId);
                });

            migrationBuilder.CreateTable(
                name: "LocationDistricts",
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
                    table.PrimaryKey("PK__location__2BAEF7102781BC57", x => x.DistrictId);
                    table.ForeignKey(
                        name: "FK__locationD__state__38996AB5",
                        column: x => x.StateId,
                        principalTable: "LocationStates",
                        principalColumn: "StateId");
                });

            migrationBuilder.CreateTable(
                name: "LocationStates_ML",
                columns: table => new
                {
                    statetranslationid = table.Column<int>(type: "integer", nullable: false),
                    StateName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    LanguageCode = table.Column<int>(type: "integer", nullable: true),
                    StateId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__location__6266204CC828DE42", x => x.statetranslationid);
                    table.ForeignKey(
                        name: "FK__locationS__state__440B1D61",
                        column: x => x.StateId,
                        principalTable: "LocationStates",
                        principalColumn: "StateId");
                });

            migrationBuilder.CreateTable(
                name: "TblRoleMenus",
                columns: table => new
                {
                    RoleMenuId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RoleId = table.Column<int>(type: "integer", nullable: true),
                    MenuId = table.Column<int>(type: "integer", nullable: true),
                    CanView = table.Column<bool>(type: "boolean", nullable: true),
                    CanCreate = table.Column<bool>(type: "boolean", nullable: true),
                    CanEdit = table.Column<bool>(type: "boolean", nullable: true),
                    CanDelete = table.Column<bool>(type: "boolean", nullable: true),
                    CreatedAt = table.Column<DateOnly>(type: "date", nullable: true),
                    CreatedBy = table.Column<decimal>(type: "numeric(18)", precision: 18, nullable: true),
                    UpdatedAt = table.Column<DateOnly>(type: "date", nullable: true),
                    UpdatedBy = table.Column<decimal>(type: "numeric(18)", precision: 18, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblRoleM__4E3921ECDDED8B79", x => x.RoleMenuId);
                    table.ForeignKey(
                        name: "FK__tblRoleMe__menuI__571DF1D5",
                        column: x => x.MenuId,
                        principalTable: "MstMenus",
                        principalColumn: "menu_id");
                    table.ForeignKey(
                        name: "FK__tblRoleMe__roleI__5629CD9C",
                        column: x => x.RoleId,
                        principalTable: "MstRoles",
                        principalColumn: "RoleId");
                });

            migrationBuilder.CreateTable(
                name: "TblUsers",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    patnerId = table.Column<int>(type: "integer", nullable: true),
                    RoleId = table.Column<int>(type: "integer", nullable: true),
                    UserName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    IsEmailVerified = table.Column<bool>(type: "boolean", nullable: true),
                    MobileNumber = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    isMobileVerfied = table.Column<bool>(type: "boolean", nullable: true),
                    OtpEmail = table.Column<int>(type: "integer", nullable: true),
                    OtpMobile = table.Column<int>(type: "integer", nullable: true),
                    PasswordHash = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    salt = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: true),
                    IsOtpUsed = table.Column<bool>(type: "boolean", nullable: true),
                    isloggedin = table.Column<bool>(type: "boolean", nullable: true),
                    passwordResetDate = table.Column<DateOnly>(type: "date", nullable: true),
                    lastLogInDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    numberOflogin = table.Column<int>(type: "integer", nullable: true),
                    wrongloginAttempts = table.Column<int>(type: "integer", nullable: true),
                    CreatedAt = table.Column<DateOnly>(type: "date", nullable: true),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateOnly>(type: "date", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__TblUsers__CB9A1CFF38BE99C6", x => x.UserId);
                    table.ForeignKey(
                        name: "FK__TblUsers__patner__06CD04F7",
                        column: x => x.patnerId,
                        principalTable: "tblPatnerOrganitation",
                        principalColumn: "patnerId");
                    table.ForeignKey(
                        name: "FK__TblUsers__roleId__05D8E0BE",
                        column: x => x.RoleId,
                        principalTable: "MstRoles",
                        principalColumn: "RoleId");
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
                    ageYears = table.Column<int>(type: "integer", nullable: true),
                    ageMonths = table.Column<int>(type: "integer", nullable: true),
                    ageDays = table.Column<int>(type: "integer", nullable: true),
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
                    createdDate = table.Column<DateOnly>(type: "date", nullable: true),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    lastUpdatedDate = table.Column<DateOnly>(type: "date", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    centreStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__childReg__3213E83F8AAFAA1F", x => x.id);
                    table.UniqueConstraint("AK_childRegistrationAdmission_childId", x => x.childId);
                    table.ForeignKey(
                        name: "FK__childRegi__birth__4D2A7347",
                        column: x => x.birthStateId,
                        principalTable: "LocationStates",
                        principalColumn: "StateId");
                    table.ForeignKey(
                        name: "FK__childRegi__birth__4E1E9780",
                        column: x => x.birthDistrictId,
                        principalTable: "LocationDistricts",
                        principalColumn: "DistrictId");
                    table.ForeignKey(
                        name: "FK__childRegi__nativ__4F12BBB9",
                        column: x => x.nativeStateId,
                        principalTable: "LocationStates",
                        principalColumn: "StateId");
                    table.ForeignKey(
                        name: "FK__childRegi__nativ__5006DFF2",
                        column: x => x.nativeDistrictId,
                        principalTable: "LocationDistricts",
                        principalColumn: "DistrictId");
                });

            migrationBuilder.CreateTable(
                name: "LocationBlocks",
                columns: table => new
                {
                    BlockId = table.Column<int>(type: "integer", nullable: false),
                    BlockName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    BlockCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: true),
                    RegionId = table.Column<int>(type: "integer", nullable: true),
                    DistrictId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__location__17B8445ADCA53FFC", x => x.BlockId);
                    table.ForeignKey(
                        name: "FK__locationB__distr__3B75D760",
                        column: x => x.DistrictId,
                        principalTable: "LocationDistricts",
                        principalColumn: "DistrictId");
                });

            migrationBuilder.CreateTable(
                name: "LocationDistricts_ML",
                columns: table => new
                {
                    districttranslationid = table.Column<int>(type: "integer", nullable: false),
                    DistrictName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    LanguageCode = table.Column<int>(type: "integer", nullable: true),
                    DistrictId = table.Column<int>(type: "integer", nullable: true),
                    StateId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__location__6B00D94147BFD6D0", x => x.districttranslationid);
                    table.ForeignKey(
                        name: "FK__locationD__distr__46E78A0C",
                        column: x => x.DistrictId,
                        principalTable: "LocationDistricts",
                        principalColumn: "DistrictId");
                    table.ForeignKey(
                        name: "FK__locationD__state__47DBAE45",
                        column: x => x.StateId,
                        principalTable: "LocationStates",
                        principalColumn: "StateId");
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
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    lastUpdatedDate = table.Column<DateOnly>(type: "date", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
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
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    lastUpdatedDate = table.Column<DateOnly>(type: "date", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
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
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    lastUpdatedDate = table.Column<DateOnly>(type: "date", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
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
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    lastUpdatedDate = table.Column<DateOnly>(type: "date", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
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
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    lastUpdatedDate = table.Column<DateOnly>(type: "date", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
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
                name: "LocationBlocks_ML",
                columns: table => new
                {
                    blocktranslationid = table.Column<int>(type: "integer", nullable: false),
                    BlockName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    LanguageCode = table.Column<int>(type: "integer", nullable: true),
                    BlockId = table.Column<int>(type: "integer", nullable: true),
                    DistrictId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__location__BC9FB7D2E1FB2807", x => x.blocktranslationid);
                    table.ForeignKey(
                        name: "FK__locationB__block__4AB81AF0",
                        column: x => x.BlockId,
                        principalTable: "LocationBlocks",
                        principalColumn: "BlockId");
                    table.ForeignKey(
                        name: "FK__locationB__distr__4BAC3F29",
                        column: x => x.DistrictId,
                        principalTable: "LocationDistricts",
                        principalColumn: "DistrictId");
                });

            migrationBuilder.CreateTable(
                name: "LocationGp",
                columns: table => new
                {
                    VillageId = table.Column<int>(type: "integer", nullable: false),
                    BlockId = table.Column<int>(type: "integer", nullable: true),
                    gpName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    gpCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    pinCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: true),
                    RegionId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__location__45BD6F7C3FA1BFAF", x => x.VillageId);
                    table.ForeignKey(
                        name: "FK__locationG__block__3E52440B",
                        column: x => x.BlockId,
                        principalTable: "LocationBlocks",
                        principalColumn: "BlockId");
                });

            migrationBuilder.CreateTable(
                name: "LocationGp_ML",
                columns: table => new
                {
                    gptranslationid = table.Column<int>(type: "integer", nullable: false),
                    gpName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    LanguageCode = table.Column<int>(type: "integer", nullable: true),
                    VillageId = table.Column<int>(type: "integer", nullable: true),
                    BlockId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocationGp_ML", x => x.gptranslationid);
                    table.ForeignKey(
                        name: "FK_LocationGp_ML_LocationBlocks",
                        column: x => x.BlockId,
                        principalTable: "LocationBlocks",
                        principalColumn: "BlockId");
                    table.ForeignKey(
                        name: "FK_LocationGp_ML_LocationGp",
                        column: x => x.VillageId,
                        principalTable: "LocationGp",
                        principalColumn: "VillageId");
                });

            migrationBuilder.CreateTable(
                name: "locationVillage",
                columns: table => new
                {
                    VillageId = table.Column<int>(type: "integer", nullable: false),
                    GpId = table.Column<int>(type: "integer", nullable: true),
                    GpName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    GpCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    pinCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: true),
                    RegionId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__location__C53B3E88F424F372", x => x.VillageId);
                    table.ForeignKey(
                        name: "FK__locationVi__gpId__412EB0B6",
                        column: x => x.VillageId,
                        principalTable: "LocationGp",
                        principalColumn: "VillageId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "centerStructure",
                columns: table => new
                {
                    centreId = table.Column<int>(type: "integer", nullable: false),
                    centreCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    centreName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    PatnerId = table.Column<int>(type: "integer", nullable: true),
                    centreRegionId = table.Column<int>(type: "integer", nullable: true),
                    centerModelTypeId = table.Column<int>(type: "integer", nullable: true),
                    StateId = table.Column<int>(type: "integer", nullable: true),
                    DistrictId = table.Column<int>(type: "integer", nullable: true),
                    BlockId = table.Column<int>(type: "integer", nullable: true),
                    VillageId = table.Column<int>(type: "integer", nullable: true),
                    GpId = table.Column<int>(type: "integer", nullable: true),
                    centerSetting = table.Column<int>(type: "integer", nullable: true),
                    centerSubSetting = table.Column<int>(type: "integer", nullable: true),
                    centerCapacity = table.Column<int>(type: "integer", nullable: true),
                    createdDate = table.Column<DateOnly>(type: "date", nullable: true),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    lastUpdatedDate = table.Column<DateOnly>(type: "date", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    centreStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__centerSt__0AE73BD87759840F", x => x.centreId);
                    table.ForeignKey(
                        name: "FK__centerStr__block__6477ECF3",
                        column: x => x.BlockId,
                        principalTable: "LocationBlocks",
                        principalColumn: "BlockId");
                    table.ForeignKey(
                        name: "FK__centerStr__distr__6383C8BA",
                        column: x => x.DistrictId,
                        principalTable: "LocationDistricts",
                        principalColumn: "DistrictId");
                    table.ForeignKey(
                        name: "FK__centerStr__partn__03F0984C",
                        column: x => x.PatnerId,
                        principalTable: "tblPatnerOrganitation",
                        principalColumn: "patnerId");
                    table.ForeignKey(
                        name: "FK__centerStr__state__628FA481",
                        column: x => x.StateId,
                        principalTable: "LocationStates",
                        principalColumn: "StateId");
                    table.ForeignKey(
                        name: "FK__centerStr__villa__66603565",
                        column: x => x.VillageId,
                        principalTable: "locationVillage",
                        principalColumn: "VillageId");
                    table.ForeignKey(
                        name: "FK__centerStru__gpId__656C112C",
                        column: x => x.VillageId,
                        principalTable: "LocationGp",
                        principalColumn: "VillageId");
                });

            migrationBuilder.CreateTable(
                name: "locationVillage_ML",
                columns: table => new
                {
                    Gptranslationid = table.Column<int>(type: "integer", nullable: false),
                    GpName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    LanguageCode = table.Column<int>(type: "integer", nullable: true),
                    GpId = table.Column<int>(type: "integer", nullable: true),
                    BlockId = table.Column<int>(type: "integer", nullable: true),
                    VillageId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_locationVillage_ML", x => x.Gptranslationid);
                    table.ForeignKey(
                        name: "FK_locationVillage_ML_LocationBlocks",
                        column: x => x.BlockId,
                        principalTable: "LocationBlocks",
                        principalColumn: "BlockId");
                    table.ForeignKey(
                        name: "FK_locationVillage_ML_LocationGp",
                        column: x => x.VillageId,
                        principalTable: "LocationGp",
                        principalColumn: "VillageId");
                    table.ForeignKey(
                        name: "FK_locationVillage_ML_locationVillage",
                        column: x => x.VillageId,
                        principalTable: "locationVillage",
                        principalColumn: "VillageId",
                        onDelete: ReferentialAction.Cascade);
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
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    lastUpdatedDate = table.Column<DateOnly>(type: "date", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    centreStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblChild__3213E83F303C4C3A", x => x.id);
                    table.ForeignKey(
                        name: "FK__tblChildA__centr__30C33EC3",
                        column: x => x.centreId,
                        principalTable: "centerStructure",
                        principalColumn: "centreId");
                    table.ForeignKey(
                        name: "FK__tblChildA__child__1F98B2C1",
                        column: x => x.childId,
                        principalTable: "childRegistrationAdmission",
                        principalColumn: "childId");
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
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    lastUpdatedDate = table.Column<DateOnly>(type: "date", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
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
                        name: "FK__tblChildT__curre__1BC821DD",
                        column: x => x.currentCenterId,
                        principalTable: "centerStructure",
                        principalColumn: "centreId");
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
                    table.ForeignKey(
                        name: "FK__tblChildT__newCe__1CBC4616",
                        column: x => x.newCenterId,
                        principalTable: "centerStructure",
                        principalColumn: "centreId");
                });

            migrationBuilder.CreateTable(
                name: "TblUsersGeography",
                columns: table => new
                {
                    MappingId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: true),
                    StateId = table.Column<int>(type: "integer", nullable: true),
                    DistrictId = table.Column<int>(type: "integer", nullable: true),
                    BlockId = table.Column<int>(type: "integer", nullable: true),
                    GpId = table.Column<int>(type: "integer", nullable: true),
                    VillageId = table.Column<int>(type: "integer", nullable: false),
                    centerId = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: true),
                    CreatedAt = table.Column<DateOnly>(type: "date", nullable: true),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateOnly>(type: "date", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblUsersGeography", x => x.MappingId);
                    table.ForeignKey(
                        name: "FK_TblUsersGeography_LocationBlocks",
                        column: x => x.BlockId,
                        principalTable: "LocationBlocks",
                        principalColumn: "BlockId");
                    table.ForeignKey(
                        name: "FK_TblUsersGeography_LocationGp",
                        column: x => x.VillageId,
                        principalTable: "LocationGp",
                        principalColumn: "VillageId");
                    table.ForeignKey(
                        name: "FK_TblUsersGeography_LocationStates",
                        column: x => x.StateId,
                        principalTable: "LocationStates",
                        principalColumn: "StateId");
                    table.ForeignKey(
                        name: "FK_TblUsersGeography_centerStructure",
                        column: x => x.centerId,
                        principalTable: "centerStructure",
                        principalColumn: "centreId");
                    table.ForeignKey(
                        name: "FK_TblUsersGeography_locationVillage",
                        column: x => x.VillageId,
                        principalTable: "locationVillage",
                        principalColumn: "VillageId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_centerStructure_blockId",
                table: "centerStructure",
                column: "BlockId");

            migrationBuilder.CreateIndex(
                name: "IX_centerStructure_districtId",
                table: "centerStructure",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_centerStructure_gpId",
                table: "centerStructure",
                column: "VillageId");

            migrationBuilder.CreateIndex(
                name: "IX_centerStructure_partnerId",
                table: "centerStructure",
                column: "PatnerId");

            migrationBuilder.CreateIndex(
                name: "IX_centerStructure_stateId",
                table: "centerStructure",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_centerStructure_villageId",
                table: "centerStructure",
                column: "VillageId");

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
                name: "IX_LocationBlocks_districtId",
                table: "LocationBlocks",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_LocationBlocks_ML_blockId",
                table: "LocationBlocks_ML",
                column: "BlockId");

            migrationBuilder.CreateIndex(
                name: "IX_LocationBlocks_ML_districtId",
                table: "LocationBlocks_ML",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_LocationDistricts_stateId",
                table: "LocationDistricts",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_LocationDistricts_ML_districtId",
                table: "LocationDistricts_ML",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_LocationDistricts_ML_stateId",
                table: "LocationDistricts_ML",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_LocationGp_blockId",
                table: "LocationGp",
                column: "BlockId");

            migrationBuilder.CreateIndex(
                name: "IX_LocationGp_ML_blockId",
                table: "LocationGp_ML",
                column: "BlockId");

            migrationBuilder.CreateIndex(
                name: "IX_LocationGp_ML_gpId",
                table: "LocationGp_ML",
                column: "VillageId");

            migrationBuilder.CreateIndex(
                name: "IX_LocationStates_ML_stateid",
                table: "LocationStates_ML",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_locationVillage_gpId",
                table: "locationVillage",
                column: "VillageId");

            migrationBuilder.CreateIndex(
                name: "IX_locationVillage_ML_blockId",
                table: "locationVillage_ML",
                column: "BlockId");

            migrationBuilder.CreateIndex(
                name: "IX_locationVillage_ML_gpId",
                table: "locationVillage_ML",
                column: "VillageId");

            migrationBuilder.CreateIndex(
                name: "IX_locationVillage_ML_villageId",
                table: "locationVillage_ML",
                column: "VillageId");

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
                name: "IX_tblNutritionTrackingDaily_childId",
                table: "tblNutritionTrackingDaily",
                column: "childId");

            migrationBuilder.CreateIndex(
                name: "IX_tblNutritionTrackingMonthly_childId",
                table: "tblNutritionTrackingMonthly",
                column: "childId");

            migrationBuilder.CreateIndex(
                name: "IX_TblRoleMenus_menuId",
                table: "TblRoleMenus",
                column: "MenuId");

            migrationBuilder.CreateIndex(
                name: "IX_TblRoleMenus_roleId",
                table: "TblRoleMenus",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_TblUsers_patnerId",
                table: "TblUsers",
                column: "patnerId");

            migrationBuilder.CreateIndex(
                name: "IX_TblUsers_roleId",
                table: "TblUsers",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_TblUsersGeography_blockId",
                table: "TblUsersGeography",
                column: "BlockId");

            migrationBuilder.CreateIndex(
                name: "IX_TblUsersGeography_centerId",
                table: "TblUsersGeography",
                column: "centerId");

            migrationBuilder.CreateIndex(
                name: "IX_TblUsersGeography_gpId",
                table: "TblUsersGeography",
                column: "VillageId");

            migrationBuilder.CreateIndex(
                name: "IX_TblUsersGeography_stateId",
                table: "TblUsersGeography",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_TblUsersGeography_villageId",
                table: "TblUsersGeography",
                column: "VillageId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LocationBlocks_ML");

            migrationBuilder.DropTable(
                name: "LocationDistricts_ML");

            migrationBuilder.DropTable(
                name: "LocationGp_ML");

            migrationBuilder.DropTable(
                name: "LocationStates_ML");

            migrationBuilder.DropTable(
                name: "locationVillage_ML");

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
                name: "tblNutritionTrackingDaily");

            migrationBuilder.DropTable(
                name: "tblNutritionTrackingMonthly");

            migrationBuilder.DropTable(
                name: "TblPendingRegistrationId");

            migrationBuilder.DropTable(
                name: "TblRoleMenus");

            migrationBuilder.DropTable(
                name: "TblUsers");

            migrationBuilder.DropTable(
                name: "TblUsersGeography");

            migrationBuilder.DropTable(
                name: "tblImmunizationList");

            migrationBuilder.DropTable(
                name: "tblChildCategories");

            migrationBuilder.DropTable(
                name: "childRegistrationAdmission");

            migrationBuilder.DropTable(
                name: "MstMenus");

            migrationBuilder.DropTable(
                name: "MstRoles");

            migrationBuilder.DropTable(
                name: "centerStructure");

            migrationBuilder.DropTable(
                name: "tblPatnerOrganitation");

            migrationBuilder.DropTable(
                name: "locationVillage");

            migrationBuilder.DropTable(
                name: "LocationGp");

            migrationBuilder.DropTable(
                name: "LocationBlocks");

            migrationBuilder.DropTable(
                name: "LocationDistricts");

            migrationBuilder.DropTable(
                name: "LocationStates");
        }
    }
}
