using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace edu.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class _1_0_0 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "edu");

            migrationBuilder.CreateTable(
                name: "BloodGroups",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BloodGroups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Employees",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: true),
                    ExternalSubject = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    ExternalAccountRef = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FeePenalityTypes",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeePenalityTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FeeReminders",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DueDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AfterDueDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FirstRemainder = table.Column<string>(type: "text", nullable: false),
                    SecondRemainder = table.Column<string>(type: "text", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeeReminders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FrequencyTypes",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FrequencyTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OrgSessions",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    StartDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EndDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrgSessions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OrgTasks",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrgTasks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Periods",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ClassId = table.Column<int>(type: "integer", nullable: false),
                    OrgBatchId = table.Column<int>(type: "integer", nullable: false),
                    PeriodFrequencyTypeId = table.Column<int>(type: "integer", nullable: false),
                    DueDay = table.Column<int>(type: "integer", nullable: false),
                    DueWeekDay = table.Column<int>(type: "integer", nullable: false),
                    StartTime = table.Column<TimeSpan>(type: "interval", nullable: false),
                    CloseTime = table.Column<TimeSpan>(type: "interval", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Periods", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProfileDocuments",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FileUrl = table.Column<string>(type: "text", nullable: true),
                    FileName = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProfileDocuments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StudyBoardTypes",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    ShortName = table.Column<string>(type: "text", nullable: false),
                    IsJuniorBoard = table.Column<bool>(type: "boolean", nullable: false),
                    IsSeniorBoard = table.Column<bool>(type: "boolean", nullable: false),
                    IsGraduateBoard = table.Column<bool>(type: "boolean", nullable: false),
                    CountryId = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudyBoardTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StudyDegreeTypes",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    MasterType = table.Column<string>(type: "text", nullable: false),
                    CountryId = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudyDegreeTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StudyLevelTypes",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    MasterType = table.Column<string>(type: "text", nullable: false),
                    CountryId = table.Column<int>(type: "integer", nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudyLevelTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StudyModeTypes",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    IsDefault = table.Column<bool>(type: "boolean", nullable: true),
                    SortOrder = table.Column<int>(type: "integer", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudyModeTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StudyStreamTypes",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    MasterType = table.Column<string>(type: "text", nullable: false),
                    CountryId = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudyStreamTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TransportRoutes",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    OwnerName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    OwnerContactNo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransportRoutes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TransportRouteSchedules",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    VechileId = table.Column<int>(type: "integer", nullable: false),
                    RouteId = table.Column<int>(type: "integer", nullable: false),
                    StartTime = table.Column<TimeSpan>(type: "interval", nullable: false),
                    ExecutiveId = table.Column<Guid>(type: "uuid", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransportRouteSchedules", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Transports",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    VendorId = table.Column<int>(type: "integer", nullable: true),
                    ContactNo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transports", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TransportUsers",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    VechileId = table.Column<int>(type: "integer", nullable: false),
                    ExternalSubject = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransportUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserGenderTypes",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserGenderTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserMaritalStatusTypes",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserMaritalStatusTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserReservationCategoryTypes",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserReservationCategoryTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Vechiles",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    No = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    TransportId = table.Column<int>(type: "integer", nullable: true),
                    InsuranceDueOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    RoadTaxDueOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vechiles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FeePenalityTypeRules",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PenalityTypeId = table.Column<int>(type: "integer", nullable: false),
                    FromDay = table.Column<int>(type: "integer", nullable: false),
                    ToDay = table.Column<int>(type: "integer", nullable: false),
                    Value = table.Column<float>(type: "real", nullable: false),
                    PenaltyFrequency = table.Column<int>(type: "integer", nullable: false),
                    CalculationType = table.Column<int>(type: "integer", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeePenalityTypeRules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeePenalityTypeRules_FeePenalityTypes_PenalityTypeId",
                        column: x => x.PenalityTypeId,
                        principalSchema: "edu",
                        principalTable: "FeePenalityTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FeeTypes",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    CountryId = table.Column<int>(type: "integer", nullable: false),
                    IsRefundable = table.Column<bool>(type: "boolean", nullable: true),
                    ExternalAccountRef = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    SortOrder = table.Column<int>(type: "integer", nullable: true),
                    Amount = table.Column<decimal>(type: "numeric", nullable: false),
                    DefaultFrequencyTypeId = table.Column<int>(type: "integer", nullable: true),
                    DepositDurationType = table.Column<int>(type: "integer", nullable: true),
                    DefaultTaskId = table.Column<int>(type: "integer", nullable: true),
                    DefaultDay = table.Column<int>(type: "integer", nullable: true),
                    DefaultMonth = table.Column<int>(type: "integer", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeeTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeeTypes_FrequencyTypes_DefaultFrequencyTypeId",
                        column: x => x.DefaultFrequencyTypeId,
                        principalSchema: "edu",
                        principalTable: "FrequencyTypes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FeeTypes_OrgTasks_DefaultTaskId",
                        column: x => x.DefaultTaskId,
                        principalSchema: "edu",
                        principalTable: "OrgTasks",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "StudyProgramTypes",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    StudyLevelId = table.Column<int>(type: "integer", nullable: false),
                    CountryId = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudyProgramTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudyProgramTypes_StudyLevelTypes_StudyLevelId",
                        column: x => x.StudyLevelId,
                        principalSchema: "edu",
                        principalTable: "StudyLevelTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrgBatches",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    StartDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    OrgSessionId = table.Column<int>(type: "integer", nullable: false),
                    StudyModeTypeId = table.Column<int>(type: "integer", nullable: true),
                    IsDemo = table.Column<bool>(type: "boolean", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false),
                    OrgBranchId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrgBatches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrgBatches_OrgSessions_OrgSessionId",
                        column: x => x.OrgSessionId,
                        principalSchema: "edu",
                        principalTable: "OrgSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrgBatches_StudyModeTypes_StudyModeTypeId",
                        column: x => x.StudyModeTypeId,
                        principalSchema: "edu",
                        principalTable: "StudyModeTypes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "OrgClasses",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    StudyModeTypeId = table.Column<int>(type: "integer", nullable: false),
                    ClassTeacherId = table.Column<Guid>(type: "uuid", nullable: true),
                    IsDemo = table.Column<bool>(type: "boolean", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false),
                    OrgBranchId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrgClasses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrgClasses_Employees_ClassTeacherId",
                        column: x => x.ClassTeacherId,
                        principalSchema: "edu",
                        principalTable: "Employees",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_OrgClasses_StudyModeTypes_StudyModeTypeId",
                        column: x => x.StudyModeTypeId,
                        principalSchema: "edu",
                        principalTable: "StudyModeTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FeeConcessionTypes",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    CalculationType = table.Column<int>(type: "integer", nullable: true),
                    CalculationValue = table.Column<double>(type: "double precision", nullable: false),
                    Remark = table.Column<string>(type: "text", nullable: true),
                    ReservationCategoryId = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeeConcessionTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeeConcessionTypes_UserReservationCategoryTypes_Reservation~",
                        column: x => x.ReservationCategoryId,
                        principalSchema: "edu",
                        principalTable: "UserReservationCategoryTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ExternalSubject = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Title = table.Column<string>(type: "text", nullable: true),
                    FName = table.Column<string>(type: "text", nullable: false),
                    LName = table.Column<string>(type: "text", nullable: false),
                    DOB = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    GenderId = table.Column<int>(type: "integer", nullable: true),
                    MaritalStatusId = table.Column<int>(type: "integer", nullable: true),
                    BloodGroupId = table.Column<int>(type: "integer", nullable: true),
                    NationalityId = table.Column<int>(type: "integer", nullable: true),
                    RegistrationNo = table.Column<string>(type: "text", nullable: false),
                    RegistrationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CasteId = table.Column<int>(type: "integer", nullable: true),
                    ReservationCategoryId = table.Column<int>(type: "integer", nullable: true),
                    Address = table.Column<string>(type: "text", nullable: false),
                    PincodeId = table.Column<int>(type: "integer", nullable: true),
                    Phone = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    GuardianExternalAccountRef = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    ProfileId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsDemo = table.Column<bool>(type: "boolean", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Students_BloodGroups_BloodGroupId",
                        column: x => x.BloodGroupId,
                        principalSchema: "edu",
                        principalTable: "BloodGroups",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Students_ProfileDocuments_ProfileId",
                        column: x => x.ProfileId,
                        principalSchema: "edu",
                        principalTable: "ProfileDocuments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Students_UserGenderTypes_GenderId",
                        column: x => x.GenderId,
                        principalSchema: "edu",
                        principalTable: "UserGenderTypes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Students_UserMaritalStatusTypes_MaritalStatusId",
                        column: x => x.MaritalStatusId,
                        principalSchema: "edu",
                        principalTable: "UserMaritalStatusTypes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Students_UserReservationCategoryTypes_ReservationCategoryId",
                        column: x => x.ReservationCategoryId,
                        principalSchema: "edu",
                        principalTable: "UserReservationCategoryTypes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "FeeTaxes",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FeeTypeId = table.Column<int>(type: "integer", nullable: false),
                    ExternalTaxRef = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    StudyModeTypeId = table.Column<int>(type: "integer", nullable: false),
                    StudyLevelTypeId = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeeTaxes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeeTaxes_FeeTypes_FeeTypeId",
                        column: x => x.FeeTypeId,
                        principalSchema: "edu",
                        principalTable: "FeeTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FeeTaxes_StudyLevelTypes_StudyLevelTypeId",
                        column: x => x.StudyLevelTypeId,
                        principalSchema: "edu",
                        principalTable: "StudyLevelTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FeeTaxes_StudyModeTypes_StudyModeTypeId",
                        column: x => x.StudyModeTypeId,
                        principalSchema: "edu",
                        principalTable: "StudyModeTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Courses",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CountryId = table.Column<int>(type: "integer", nullable: false),
                    StudyLevelId = table.Column<int>(type: "integer", nullable: false),
                    StudyStreamId = table.Column<int>(type: "integer", nullable: false),
                    StudyDegreeId = table.Column<int>(type: "integer", nullable: false),
                    StudyProgramId = table.Column<int>(type: "integer", nullable: false),
                    Eligibility = table.Column<int>(type: "integer", nullable: false),
                    Division = table.Column<int>(type: "integer", nullable: false),
                    DurationType = table.Column<int>(type: "integer", nullable: false),
                    DurationTerm = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Abbreviation = table.Column<string>(type: "text", nullable: true),
                    CourseCode = table.Column<string>(type: "text", nullable: true),
                    ReservationRemark = table.Column<string>(type: "text", nullable: true),
                    AccreditedByInsitute = table.Column<string>(type: "text", nullable: true),
                    AccreditationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ParentId = table.Column<int>(type: "integer", nullable: true),
                    DepartmentId = table.Column<int>(type: "integer", nullable: true),
                    TotalSeat = table.Column<int>(type: "integer", nullable: true),
                    Duration = table.Column<double>(type: "double precision", nullable: true),
                    Source = table.Column<string>(type: "text", nullable: true),
                    IsDemo = table.Column<bool>(type: "boolean", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Courses_StudyDegreeTypes_StudyDegreeId",
                        column: x => x.StudyDegreeId,
                        principalSchema: "edu",
                        principalTable: "StudyDegreeTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Courses_StudyLevelTypes_StudyLevelId",
                        column: x => x.StudyLevelId,
                        principalSchema: "edu",
                        principalTable: "StudyLevelTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Courses_StudyProgramTypes_StudyProgramId",
                        column: x => x.StudyProgramId,
                        principalSchema: "edu",
                        principalTable: "StudyProgramTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Courses_StudyStreamTypes_StudyStreamId",
                        column: x => x.StudyStreamId,
                        principalSchema: "edu",
                        principalTable: "StudyStreamTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrgClassSections",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    OrgClassId = table.Column<int>(type: "integer", nullable: false),
                    IsDemo = table.Column<bool>(type: "boolean", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrgClassSections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrgClassSections_OrgClasses_OrgClassId",
                        column: x => x.OrgClassId,
                        principalSchema: "edu",
                        principalTable: "OrgClasses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CourseBranchMappings",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CourseId = table.Column<int>(type: "integer", nullable: false),
                    IsRunning = table.Column<bool>(type: "boolean", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false),
                    OrgBranchId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseBranchMappings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CourseBranchMappings_Courses_CourseId",
                        column: x => x.CourseId,
                        principalSchema: "edu",
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CourseSections",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Code = table.Column<string>(type: "text", nullable: false),
                    CourseId = table.Column<int>(type: "integer", nullable: false),
                    LateralEntryAllowed = table.Column<bool>(type: "boolean", nullable: true),
                    IsDemo = table.Column<bool>(type: "boolean", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseSections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CourseSections_Courses_CourseId",
                        column: x => x.CourseId,
                        principalSchema: "edu",
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CourseStudyModes",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    CourseId = table.Column<int>(type: "integer", nullable: false),
                    StudyModeTypeId = table.Column<int>(type: "integer", nullable: false),
                    IsDemo = table.Column<bool>(type: "boolean", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseStudyModes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CourseStudyModes_Courses_CourseId",
                        column: x => x.CourseId,
                        principalSchema: "edu",
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CourseStudyModes_StudyModeTypes_StudyModeTypeId",
                        column: x => x.StudyModeTypeId,
                        principalSchema: "edu",
                        principalTable: "StudyModeTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FeePlans",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    OrgSessionId = table.Column<int>(type: "integer", nullable: false),
                    StudyModeTypeId = table.Column<int>(type: "integer", nullable: false),
                    LevelTypeId = table.Column<int>(type: "integer", nullable: false),
                    CourseId = table.Column<int>(type: "integer", nullable: true),
                    CourseSectionId = table.Column<int>(type: "integer", nullable: true),
                    IsDemo = table.Column<bool>(type: "boolean", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false),
                    OrgBranchId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeePlans", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeePlans_CourseSections_CourseSectionId",
                        column: x => x.CourseSectionId,
                        principalSchema: "edu",
                        principalTable: "CourseSections",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FeePlans_Courses_CourseId",
                        column: x => x.CourseId,
                        principalSchema: "edu",
                        principalTable: "Courses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FeePlans_OrgSessions_OrgSessionId",
                        column: x => x.OrgSessionId,
                        principalSchema: "edu",
                        principalTable: "OrgSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FeePlans_StudyLevelTypes_LevelTypeId",
                        column: x => x.LevelTypeId,
                        principalSchema: "edu",
                        principalTable: "StudyLevelTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FeePlans_StudyModeTypes_StudyModeTypeId",
                        column: x => x.StudyModeTypeId,
                        principalSchema: "edu",
                        principalTable: "StudyModeTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Subjects",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Code = table.Column<string>(type: "text", nullable: false),
                    CourseId = table.Column<int>(type: "integer", nullable: false),
                    CourseSectionId = table.Column<int>(type: "integer", nullable: false),
                    IsDemo = table.Column<bool>(type: "boolean", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subjects", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Subjects_CourseSections_CourseSectionId",
                        column: x => x.CourseSectionId,
                        principalSchema: "edu",
                        principalTable: "CourseSections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FeeStructures",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FeePlanId = table.Column<int>(type: "integer", nullable: false),
                    FeeTypeId = table.Column<int>(type: "integer", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric", nullable: false),
                    TaxAmount = table.Column<decimal>(type: "numeric", nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: true),
                    FrequencyTypeId = table.Column<int>(type: "integer", nullable: false),
                    DepositDurationType = table.Column<int>(type: "integer", nullable: true),
                    IsDemo = table.Column<bool>(type: "boolean", nullable: true),
                    DefaultDay = table.Column<int>(type: "integer", nullable: true),
                    DefaultMonth = table.Column<int>(type: "integer", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeeStructures", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeeStructures_FeePlans_FeePlanId",
                        column: x => x.FeePlanId,
                        principalSchema: "edu",
                        principalTable: "FeePlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FeeStructures_FeeTypes_FeeTypeId",
                        column: x => x.FeeTypeId,
                        principalSchema: "edu",
                        principalTable: "FeeTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FeeStructures_FrequencyTypes_FrequencyTypeId",
                        column: x => x.FrequencyTypeId,
                        principalSchema: "edu",
                        principalTable: "FrequencyTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StudentBatches",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    StudentId = table.Column<Guid>(type: "uuid", nullable: false),
                    LastExamResultDocumentId = table.Column<Guid>(type: "uuid", nullable: true),
                    ApplicationFormNo = table.Column<string>(type: "text", nullable: false),
                    RollNo = table.Column<string>(type: "text", nullable: false),
                    EnrollmentDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    OrgClassId = table.Column<int>(type: "integer", nullable: false),
                    ClassSectionId = table.Column<int>(type: "integer", nullable: false),
                    CourseId = table.Column<int>(type: "integer", nullable: false),
                    CourseSectionId = table.Column<int>(type: "integer", nullable: false),
                    OrgBatchId = table.Column<int>(type: "integer", nullable: false),
                    LastExamName = table.Column<string>(type: "text", nullable: false),
                    LastExamBoard = table.Column<string>(type: "text", nullable: false),
                    FeePlanId = table.Column<int>(type: "integer", nullable: false),
                    FeeConcessionTypeId = table.Column<int>(type: "integer", nullable: true),
                    FeeConcessionRemark = table.Column<string>(type: "text", nullable: false),
                    IsDemo = table.Column<bool>(type: "boolean", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentBatches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentBatches_CourseSections_CourseSectionId",
                        column: x => x.CourseSectionId,
                        principalSchema: "edu",
                        principalTable: "CourseSections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentBatches_Courses_CourseId",
                        column: x => x.CourseId,
                        principalSchema: "edu",
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentBatches_FeeConcessionTypes_FeeConcessionTypeId",
                        column: x => x.FeeConcessionTypeId,
                        principalSchema: "edu",
                        principalTable: "FeeConcessionTypes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StudentBatches_FeePlans_FeePlanId",
                        column: x => x.FeePlanId,
                        principalSchema: "edu",
                        principalTable: "FeePlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentBatches_OrgBatches_OrgBatchId",
                        column: x => x.OrgBatchId,
                        principalSchema: "edu",
                        principalTable: "OrgBatches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentBatches_OrgClassSections_ClassSectionId",
                        column: x => x.ClassSectionId,
                        principalSchema: "edu",
                        principalTable: "OrgClassSections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentBatches_OrgClasses_OrgClassId",
                        column: x => x.OrgClassId,
                        principalSchema: "edu",
                        principalTable: "OrgClasses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentBatches_Students_StudentId",
                        column: x => x.StudentId,
                        principalSchema: "edu",
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FeeStructureSchedules",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    FeePlanId = table.Column<int>(type: "integer", nullable: false),
                    FeeStructureId = table.Column<int>(type: "integer", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric", nullable: false),
                    TaxAmount = table.Column<decimal>(type: "numeric", nullable: false),
                    SchDate = table.Column<DateOnly>(type: "date", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeeStructureSchedules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeeStructureSchedules_FeePlans_FeePlanId",
                        column: x => x.FeePlanId,
                        principalSchema: "edu",
                        principalTable: "FeePlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FeeStructureSchedules_FeeStructures_FeeStructureId",
                        column: x => x.FeeStructureId,
                        principalSchema: "edu",
                        principalTable: "FeeStructures",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FeeChallans",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ChallanNo = table.Column<string>(type: "text", nullable: false),
                    StudentBatchId = table.Column<Guid>(type: "uuid", nullable: false),
                    ExternalVoucherRef = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    DueDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TotalFee = table.Column<decimal>(type: "numeric", nullable: false),
                    OrgBatchId = table.Column<int>(type: "integer", nullable: true),
                    OrgClassId = table.Column<int>(type: "integer", nullable: true),
                    OrgClassSectionId = table.Column<int>(type: "integer", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeeChallans", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeeChallans_OrgBatches_OrgBatchId",
                        column: x => x.OrgBatchId,
                        principalSchema: "edu",
                        principalTable: "OrgBatches",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FeeChallans_OrgClassSections_OrgClassSectionId",
                        column: x => x.OrgClassSectionId,
                        principalSchema: "edu",
                        principalTable: "OrgClassSections",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FeeChallans_OrgClasses_OrgClassId",
                        column: x => x.OrgClassId,
                        principalSchema: "edu",
                        principalTable: "OrgClasses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FeeChallans_StudentBatches_StudentBatchId",
                        column: x => x.StudentBatchId,
                        principalSchema: "edu",
                        principalTable: "StudentBatches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FeeChallanDetails",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ChallanId = table.Column<int>(type: "integer", nullable: false),
                    FeeStructureId = table.Column<int>(type: "integer", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric", nullable: false),
                    TaxAmount = table.Column<decimal>(type: "numeric", nullable: false),
                    Concession = table.Column<decimal>(type: "numeric", nullable: false),
                    Paid = table.Column<decimal>(type: "numeric", nullable: false),
                    SchDate = table.Column<DateOnly>(type: "date", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeeChallanDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeeChallanDetails_FeeChallans_ChallanId",
                        column: x => x.ChallanId,
                        principalSchema: "edu",
                        principalTable: "FeeChallans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FeeChallanDetails_FeeStructures_FeeStructureId",
                        column: x => x.FeeStructureId,
                        principalSchema: "edu",
                        principalTable: "FeeStructures",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FeeChallanReceipts",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    FeeChallanId = table.Column<int>(type: "integer", nullable: false),
                    DueAmount = table.Column<decimal>(type: "numeric", nullable: false),
                    ExternalVoucherRef = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    PaidAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Paid = table.Column<decimal>(type: "numeric", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeeChallanReceipts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeeChallanReceipts_FeeChallans_FeeChallanId",
                        column: x => x.FeeChallanId,
                        principalSchema: "edu",
                        principalTable: "FeeChallans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CourseBranchMappings_CourseId",
                schema: "edu",
                table: "CourseBranchMappings",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_Courses_StudyDegreeId",
                schema: "edu",
                table: "Courses",
                column: "StudyDegreeId");

            migrationBuilder.CreateIndex(
                name: "IX_Courses_StudyLevelId",
                schema: "edu",
                table: "Courses",
                column: "StudyLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_Courses_StudyProgramId",
                schema: "edu",
                table: "Courses",
                column: "StudyProgramId");

            migrationBuilder.CreateIndex(
                name: "IX_Courses_StudyStreamId",
                schema: "edu",
                table: "Courses",
                column: "StudyStreamId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseSections_CourseId",
                schema: "edu",
                table: "CourseSections",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseStudyModes_CourseId",
                schema: "edu",
                table: "CourseStudyModes",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseStudyModes_StudyModeTypeId",
                schema: "edu",
                table: "CourseStudyModes",
                column: "StudyModeTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeChallanDetails_ChallanId",
                schema: "edu",
                table: "FeeChallanDetails",
                column: "ChallanId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeChallanDetails_FeeStructureId",
                schema: "edu",
                table: "FeeChallanDetails",
                column: "FeeStructureId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeChallanReceipts_FeeChallanId",
                schema: "edu",
                table: "FeeChallanReceipts",
                column: "FeeChallanId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeChallans_OrgBatchId",
                schema: "edu",
                table: "FeeChallans",
                column: "OrgBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeChallans_OrgClassId",
                schema: "edu",
                table: "FeeChallans",
                column: "OrgClassId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeChallans_OrgClassSectionId",
                schema: "edu",
                table: "FeeChallans",
                column: "OrgClassSectionId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeChallans_StudentBatchId",
                schema: "edu",
                table: "FeeChallans",
                column: "StudentBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeConcessionTypes_ReservationCategoryId",
                schema: "edu",
                table: "FeeConcessionTypes",
                column: "ReservationCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_FeePenalityTypeRules_PenalityTypeId",
                schema: "edu",
                table: "FeePenalityTypeRules",
                column: "PenalityTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_FeePlans_CourseId",
                schema: "edu",
                table: "FeePlans",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_FeePlans_CourseSectionId",
                schema: "edu",
                table: "FeePlans",
                column: "CourseSectionId");

            migrationBuilder.CreateIndex(
                name: "IX_FeePlans_LevelTypeId",
                schema: "edu",
                table: "FeePlans",
                column: "LevelTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_FeePlans_OrgSessionId",
                schema: "edu",
                table: "FeePlans",
                column: "OrgSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_FeePlans_StudyModeTypeId",
                schema: "edu",
                table: "FeePlans",
                column: "StudyModeTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeStructures_FeePlanId",
                schema: "edu",
                table: "FeeStructures",
                column: "FeePlanId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeStructures_FeeTypeId",
                schema: "edu",
                table: "FeeStructures",
                column: "FeeTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeStructures_FrequencyTypeId",
                schema: "edu",
                table: "FeeStructures",
                column: "FrequencyTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeStructureSchedules_FeePlanId",
                schema: "edu",
                table: "FeeStructureSchedules",
                column: "FeePlanId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeStructureSchedules_FeeStructureId",
                schema: "edu",
                table: "FeeStructureSchedules",
                column: "FeeStructureId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeTaxes_FeeTypeId",
                schema: "edu",
                table: "FeeTaxes",
                column: "FeeTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeTaxes_StudyLevelTypeId",
                schema: "edu",
                table: "FeeTaxes",
                column: "StudyLevelTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeTaxes_StudyModeTypeId",
                schema: "edu",
                table: "FeeTaxes",
                column: "StudyModeTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeTypes_DefaultFrequencyTypeId",
                schema: "edu",
                table: "FeeTypes",
                column: "DefaultFrequencyTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeTypes_DefaultTaskId",
                schema: "edu",
                table: "FeeTypes",
                column: "DefaultTaskId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgBatches_OrgSessionId",
                schema: "edu",
                table: "OrgBatches",
                column: "OrgSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgBatches_StudyModeTypeId",
                schema: "edu",
                table: "OrgBatches",
                column: "StudyModeTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgClasses_ClassTeacherId",
                schema: "edu",
                table: "OrgClasses",
                column: "ClassTeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgClasses_StudyModeTypeId",
                schema: "edu",
                table: "OrgClasses",
                column: "StudyModeTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgClassSections_OrgClassId",
                schema: "edu",
                table: "OrgClassSections",
                column: "OrgClassId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentBatches_ClassSectionId",
                schema: "edu",
                table: "StudentBatches",
                column: "ClassSectionId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentBatches_CourseId",
                schema: "edu",
                table: "StudentBatches",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentBatches_CourseSectionId",
                schema: "edu",
                table: "StudentBatches",
                column: "CourseSectionId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentBatches_FeeConcessionTypeId",
                schema: "edu",
                table: "StudentBatches",
                column: "FeeConcessionTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentBatches_FeePlanId",
                schema: "edu",
                table: "StudentBatches",
                column: "FeePlanId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentBatches_OrgBatchId",
                schema: "edu",
                table: "StudentBatches",
                column: "OrgBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentBatches_OrgClassId",
                schema: "edu",
                table: "StudentBatches",
                column: "OrgClassId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentBatches_StudentId",
                schema: "edu",
                table: "StudentBatches",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_BloodGroupId",
                schema: "edu",
                table: "Students",
                column: "BloodGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_GenderId",
                schema: "edu",
                table: "Students",
                column: "GenderId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_MaritalStatusId",
                schema: "edu",
                table: "Students",
                column: "MaritalStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_ProfileId",
                schema: "edu",
                table: "Students",
                column: "ProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_ReservationCategoryId",
                schema: "edu",
                table: "Students",
                column: "ReservationCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_StudyProgramTypes_StudyLevelId",
                schema: "edu",
                table: "StudyProgramTypes",
                column: "StudyLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_Subjects_CourseSectionId",
                schema: "edu",
                table: "Subjects",
                column: "CourseSectionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CourseBranchMappings",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "CourseStudyModes",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "FeeChallanDetails",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "FeeChallanReceipts",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "FeePenalityTypeRules",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "FeeReminders",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "FeeStructureSchedules",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "FeeTaxes",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "Periods",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "StudyBoardTypes",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "Subjects",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "TransportRoutes",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "TransportRouteSchedules",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "Transports",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "TransportUsers",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "Vechiles",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "FeeChallans",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "FeePenalityTypes",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "FeeStructures",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "StudentBatches",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "FeeTypes",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "FeeConcessionTypes",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "FeePlans",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "OrgBatches",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "OrgClassSections",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "Students",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "FrequencyTypes",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "OrgTasks",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "CourseSections",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "OrgSessions",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "OrgClasses",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "BloodGroups",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "ProfileDocuments",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "UserGenderTypes",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "UserMaritalStatusTypes",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "UserReservationCategoryTypes",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "Courses",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "Employees",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "StudyModeTypes",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "StudyDegreeTypes",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "StudyProgramTypes",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "StudyStreamTypes",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "StudyLevelTypes",
                schema: "edu");
        }
    }
}
