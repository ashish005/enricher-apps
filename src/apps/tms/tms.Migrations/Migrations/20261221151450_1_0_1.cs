using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace tms.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class _1_0_1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "tms");

            migrationBuilder.CreateTable(
                name: "AuditLogs",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EntityType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    EntityId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Action = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    OldValues = table.Column<string>(type: "text", nullable: true),
                    NewValues = table.Column<string>(type: "text", nullable: true),
                    ChangedFields = table.Column<string>(type: "text", nullable: true),
                    Reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ChangedBy = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ChangedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CorrelationId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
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
                    table.PrimaryKey("PK_AuditLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AutomationJobs",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    WorkerName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    JobName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    TriggerType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    BranchId = table.Column<Guid>(type: "uuid", nullable: false),
                    BusinessDate = table.Column<DateOnly>(type: "date", nullable: false),
                    StartedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CompletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    RecordsEvaluated = table.Column<int>(type: "integer", nullable: false),
                    RecordsSucceeded = table.Column<int>(type: "integer", nullable: false),
                    RecordsFailed = table.Column<int>(type: "integer", nullable: false),
                    ErrorDetails = table.Column<string>(type: "text", nullable: true),
                    Parameters = table.Column<string>(type: "text", nullable: true),
                    Attempt = table.Column<int>(type: "integer", nullable: false),
                    OutboxMessageId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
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
                    table.PrimaryKey("PK_AutomationJobs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContractTypes",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_ContractTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ExternalSubject = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    UserId = table.Column<Guid>(type: "uuid", nullable: true),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    MobileNo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    EmailId = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    City = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    LocationLabel = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    LocationConsent = table.Column<bool>(type: "boolean", nullable: false),
                    ContactsConsent = table.Column<bool>(type: "boolean", nullable: false),
                    ConsentUpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ReferralCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    RegistrationDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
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
                    table.PrimaryKey("PK_Customers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DistributedLocks",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Resource = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    LockedBy = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    LockedUntil = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DistributedLocks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DocumentTypes",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Category = table.Column<int>(type: "integer", nullable: false),
                    IsRequired = table.Column<bool>(type: "boolean", nullable: false),
                    RequiresPhoto = table.Column<bool>(type: "boolean", nullable: false),
                    VerificationMethod = table.Column<int>(type: "integer", nullable: false),
                    ValidationPattern = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    FieldSchema = table.Column<string>(type: "text", nullable: true),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_DocumentTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DriverPayoutHeads",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    ExternalAccountRef = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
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
                    table.PrimaryKey("PK_DriverPayoutHeads", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DriverPayoutPlans",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    IsDefault = table.Column<bool>(type: "boolean", nullable: false),
                    PayoutDay = table.Column<int>(type: "integer", nullable: true),
                    WeekDay = table.Column<int>(type: "integer", nullable: true),
                    PayoutFrequency = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_DriverPayoutPlans", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FuelTypes",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_FuelTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InboxMessages",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false),
                    OrgBranchId = table.Column<Guid>(type: "uuid", nullable: false),
                    MessageId = table.Column<Guid>(type: "uuid", nullable: false),
                    MessageType = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: false),
                    Consumer = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    CorrelationId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    CausationId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    ReceivedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ProcessedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    AttemptCount = table.Column<int>(type: "integer", nullable: false),
                    LastErrorCode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    LastError = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    CurrentLeaseId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    LockedUntil = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InboxMessages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InsuranceCompanies",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false),
                    CountryId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InsuranceCompanies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InsuranceTypes",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_InsuranceTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LicenseTypes",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false),
                    CountryId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LicenseTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MessageRoutes",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MessageType = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: false),
                    Direction = table.Column<int>(type: "integer", nullable: false),
                    Provider = table.Column<int>(type: "integer", nullable: false),
                    Destination = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Priority = table.Column<int>(type: "integer", nullable: false),
                    Enabled = table.Column<bool>(type: "boolean", nullable: false),
                    MaxAttempts = table.Column<int>(type: "integer", nullable: false),
                    EffectiveFrom = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    EffectiveTo = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MessageRoutes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MetricUnitTypes",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    SortName = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("PK_MetricUnitTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RecipientKind = table.Column<int>(type: "integer", nullable: false),
                    RecipientRef = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Channel = table.Column<int>(type: "integer", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Message = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    IsRead = table.Column<bool>(type: "boolean", nullable: false),
                    ReadAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    DeliveryStatus = table.Column<int>(type: "integer", nullable: false),
                    DeliveredAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    DeliveryAttempts = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_Notifications", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OrgBranches",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false),
                    OrgBranchIdRef = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    CountryId = table.Column<int>(type: "integer", nullable: false),
                    TimeZoneId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ApplyDemoSeed = table.Column<bool>(type: "boolean", nullable: false),
                    SeedApplied = table.Column<bool>(type: "boolean", nullable: false),
                    SeedAppliedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    SeedStatusEnum = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<string>(type: "text", nullable: true),
                    SeedRequestedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    SeedNextAttemptAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrgBranches", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OrgMembers",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrgUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false),
                    OrgBranchId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrgMembers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OrgUnits",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrgIdRef = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrgUnits", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OrgUsers",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ExternalUserRef = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    MobileNo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrgUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OutboxMessages",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MessageId = table.Column<Guid>(type: "uuid", nullable: false),
                    MessageType = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: false),
                    Destination = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    CorrelationId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    CausationId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    IdempotencyKey = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    Provider = table.Column<int>(type: "integer", nullable: false),
                    Payload = table.Column<string>(type: "jsonb", nullable: false),
                    Priority = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    RetryCount = table.Column<int>(type: "integer", nullable: false),
                    MaxAttempts = table.Column<int>(type: "integer", nullable: false),
                    ProcessedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    NextRetryAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ErrorMessage = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    LeaseId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    LockedUntil = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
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
                    table.PrimaryKey("PK_OutboxMessages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RideBookingTypes",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_RideBookingTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Riders",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ExternalSubject = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    UserId = table.Column<Guid>(type: "uuid", nullable: true),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    MobileNo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    EmailId = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    City = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    LocationLabel = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    LocationConsent = table.Column<bool>(type: "boolean", nullable: false),
                    ContactsConsent = table.Column<bool>(type: "boolean", nullable: false),
                    ConsentUpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ReferralCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    RegistrationDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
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
                    table.PrimaryKey("PK_Riders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RideServiceProviders",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_RideServiceProviders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StaffAccounts",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ExternalSubject = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    EmailId = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    FullName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    MobileNo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Role = table.Column<int>(type: "integer", nullable: false),
                    LastLoginAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    FailedLoginCount = table.Column<int>(type: "integer", nullable: false),
                    LockedUntil = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    AllowedBranchIds = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("PK_StaffAccounts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TransportShifts",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    StartFrom = table.Column<TimeSpan>(type: "interval", nullable: false),
                    EndTime = table.Column<TimeSpan>(type: "interval", nullable: false),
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
                    table.PrimaryKey("PK_TransportShifts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TripSheetLineTypes",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_TripSheetLineTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VehicleCertificateTypes",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    AuthorityName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    IsDocumentRequired = table.Column<bool>(type: "boolean", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false),
                    CountryId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleCertificateTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VehicleContractors",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ExternalSubject = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    EmailId = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    MobileNo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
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
                    table.PrimaryKey("PK_VehicleContractors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VehicleManufacturers",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_VehicleManufacturers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VehiclePayoutHeads",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    ExternalAccountRef = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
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
                    table.PrimaryKey("PK_VehiclePayoutHeads", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VehiclePayoutPlans",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    IsDefault = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("PK_VehiclePayoutPlans", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VehicleTypes",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    MasterType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    IsForGoods = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("PK_VehicleTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CustomerActivities",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CustomerId = table.Column<Guid>(type: "uuid", nullable: false),
                    Action = table.Column<string>(type: "text", nullable: false),
                    Details = table.Column<string>(type: "text", nullable: true),
                    Timestamp = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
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
                    table.PrimaryKey("PK_CustomerActivities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CustomerActivities_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalSchema: "tms",
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DriverPayoutPlanHeads",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PlanId = table.Column<int>(type: "integer", nullable: false),
                    HeadId = table.Column<int>(type: "integer", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric", nullable: false),
                    BasedOn = table.Column<int>(type: "integer", nullable: false),
                    Frequency = table.Column<int>(type: "integer", nullable: false),
                    MileageMode = table.Column<int>(type: "integer", nullable: true),
                    RevenueSource = table.Column<int>(type: "integer", nullable: true),
                    RequiredPlanInclude = table.Column<int>(type: "integer", nullable: true),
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
                    table.PrimaryKey("PK_DriverPayoutPlanHeads", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DriverPayoutPlanHeads_DriverPayoutHeads_HeadId",
                        column: x => x.HeadId,
                        principalSchema: "tms",
                        principalTable: "DriverPayoutHeads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DriverPayoutPlanHeads_DriverPayoutPlans_PlanId",
                        column: x => x.PlanId,
                        principalSchema: "tms",
                        principalTable: "DriverPayoutPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ServiceLocations",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Address = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    City = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Latitude = table.Column<double>(type: "double precision", nullable: true),
                    Longitude = table.Column<double>(type: "double precision", nullable: true),
                    OrgBranchId = table.Column<Guid>(type: "uuid", nullable: false),
                    OperatingHours = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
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
                    table.PrimaryKey("PK_ServiceLocations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServiceLocations_OrgBranches_OrgBranchId",
                        column: x => x.OrgBranchId,
                        principalSchema: "tms",
                        principalTable: "OrgBranches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RenterActivities",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RenterId = table.Column<Guid>(type: "uuid", nullable: false),
                    Action = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Details = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Timestamp = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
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
                    table.PrimaryKey("PK_RenterActivities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RenterActivities_Riders_RenterId",
                        column: x => x.RenterId,
                        principalSchema: "tms",
                        principalTable: "Riders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RenterIdentityVerifications",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RenterId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    AllDocumentsVerified = table.Column<bool>(type: "boolean", nullable: false),
                    BackgroundCheckDone = table.Column<bool>(type: "boolean", nullable: false),
                    CompletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ExpiresAt = table.Column<DateOnly>(type: "date", nullable: true),
                    Metadata = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("PK_RenterIdentityVerifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RenterIdentityVerifications_Riders_RenterId",
                        column: x => x.RenterId,
                        principalSchema: "tms",
                        principalTable: "Riders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RenterReferrals",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ReferralRef = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ReferrerRenterId = table.Column<Guid>(type: "uuid", nullable: false),
                    RefereeRenterId = table.Column<Guid>(type: "uuid", nullable: false),
                    ReferralCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    RewardAmount = table.Column<decimal>(type: "numeric", nullable: false),
                    ReferralState = table.Column<int>(type: "integer", nullable: false),
                    RewardedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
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
                    table.PrimaryKey("PK_RenterReferrals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RenterReferrals_Riders_RefereeRenterId",
                        column: x => x.RefereeRenterId,
                        principalSchema: "tms",
                        principalTable: "Riders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RenterReferrals_Riders_ReferrerRenterId",
                        column: x => x.ReferrerRenterId,
                        principalSchema: "tms",
                        principalTable: "Riders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Drivers",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ExternalSubject = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    FullName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    EmailId = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    MobileNo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    PlanId = table.Column<int>(type: "integer", nullable: false),
                    LicenseTypeId = table.Column<int>(type: "integer", nullable: false),
                    LicenseNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    LicenseValidity = table.Column<DateOnly>(type: "date", nullable: false),
                    LicenseDocumentId = table.Column<int>(type: "integer", nullable: true),
                    ShiftId = table.Column<int>(type: "integer", nullable: true),
                    Experience = table.Column<int>(type: "integer", nullable: false),
                    InsuranceValidity = table.Column<DateOnly>(type: "date", nullable: false),
                    JoiningDate = table.Column<DateOnly>(type: "date", nullable: false),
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
                    table.PrimaryKey("PK_Drivers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Drivers_DriverPayoutPlans_PlanId",
                        column: x => x.PlanId,
                        principalSchema: "tms",
                        principalTable: "DriverPayoutPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Drivers_LicenseTypes_LicenseTypeId",
                        column: x => x.LicenseTypeId,
                        principalSchema: "tms",
                        principalTable: "LicenseTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Drivers_TransportShifts_ShiftId",
                        column: x => x.ShiftId,
                        principalSchema: "tms",
                        principalTable: "TransportShifts",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TripSheetLineHeads",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TripSheetLineTypeId = table.Column<int>(type: "integer", nullable: false),
                    MetricUnitTypeId = table.Column<int>(type: "integer", nullable: true),
                    Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ExternalAccountRef = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    HasMeasurement = table.Column<bool>(type: "boolean", nullable: false),
                    NeedApproval = table.Column<bool>(type: "boolean", nullable: false),
                    NeedBill = table.Column<bool>(type: "boolean", nullable: false),
                    IsBookingReceipt = table.Column<bool>(type: "boolean", nullable: false),
                    IsExpenseHead = table.Column<bool>(type: "boolean", nullable: false),
                    IsIncomeHead = table.Column<bool>(type: "boolean", nullable: false),
                    IsLedgerRequired = table.Column<bool>(type: "boolean", nullable: false),
                    DefaultPaymentMethod = table.Column<int>(type: "integer", nullable: true),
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
                    table.PrimaryKey("PK_TripSheetLineHeads", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TripSheetLineHeads_MetricUnitTypes_MetricUnitTypeId",
                        column: x => x.MetricUnitTypeId,
                        principalSchema: "tms",
                        principalTable: "MetricUnitTypes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TripSheetLineHeads_TripSheetLineTypes_TripSheetLineTypeId",
                        column: x => x.TripSheetLineTypeId,
                        principalSchema: "tms",
                        principalTable: "TripSheetLineTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VehicleInspectionHeads",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CertificateRequired = table.Column<bool>(type: "boolean", nullable: false),
                    RecurringMonths = table.Column<int>(type: "integer", nullable: true),
                    CertificateTypeId = table.Column<int>(type: "integer", nullable: true),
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
                    table.PrimaryKey("PK_VehicleInspectionHeads", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VehicleInspectionHeads_VehicleCertificateTypes_CertificateT~",
                        column: x => x.CertificateTypeId,
                        principalSchema: "tms",
                        principalTable: "VehicleCertificateTypes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "VehiclePayoutPlanHeads",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PlanId = table.Column<int>(type: "integer", nullable: false),
                    HeadId = table.Column<int>(type: "integer", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric", nullable: false),
                    BasedOn = table.Column<int>(type: "integer", nullable: false),
                    Frequency = table.Column<int>(type: "integer", nullable: false),
                    MileageMode = table.Column<int>(type: "integer", nullable: true),
                    RevenueSource = table.Column<int>(type: "integer", nullable: true),
                    RequiredPlanInclude = table.Column<int>(type: "integer", nullable: true),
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
                    table.PrimaryKey("PK_VehiclePayoutPlanHeads", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VehiclePayoutPlanHeads_VehiclePayoutHeads_HeadId",
                        column: x => x.HeadId,
                        principalSchema: "tms",
                        principalTable: "VehiclePayoutHeads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VehiclePayoutPlanHeads_VehiclePayoutPlans_PlanId",
                        column: x => x.PlanId,
                        principalSchema: "tms",
                        principalTable: "VehiclePayoutPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VehicleModels",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    ManufactureId = table.Column<int>(type: "integer", nullable: false),
                    VehicleTypeId = table.Column<int>(type: "integer", nullable: false),
                    FuelTypeId = table.Column<int>(type: "integer", nullable: false),
                    Mileage = table.Column<double>(type: "double precision", nullable: false),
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
                    table.PrimaryKey("PK_VehicleModels", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VehicleModels_FuelTypes_FuelTypeId",
                        column: x => x.FuelTypeId,
                        principalSchema: "tms",
                        principalTable: "FuelTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VehicleModels_VehicleManufacturers_ManufactureId",
                        column: x => x.ManufactureId,
                        principalSchema: "tms",
                        principalTable: "VehicleManufacturers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VehicleModels_VehicleTypes_VehicleTypeId",
                        column: x => x.VehicleTypeId,
                        principalSchema: "tms",
                        principalTable: "VehicleTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VerificationDocuments",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DocumentTypeId = table.Column<int>(type: "integer", nullable: false),
                    RenterId = table.Column<Guid>(type: "uuid", nullable: false),
                    CustomerId = table.Column<Guid>(type: "uuid", nullable: true),
                    IdentityVerificationId = table.Column<int>(type: "integer", nullable: true),
                    DocumentNumber = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    DocumentNumberMasked = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    FrontPhoto = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    BackPhoto = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    OtpVerified = table.Column<bool>(type: "boolean", nullable: false),
                    OtpVerifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    VerifiedBy = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    VerifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    RejectionReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ExpiresAt = table.Column<DateOnly>(type: "date", nullable: true),
                    FieldValues = table.Column<string>(type: "text", nullable: true),
                    Metadata = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("PK_VerificationDocuments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VerificationDocuments_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalSchema: "tms",
                        principalTable: "Customers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_VerificationDocuments_DocumentTypes_DocumentTypeId",
                        column: x => x.DocumentTypeId,
                        principalSchema: "tms",
                        principalTable: "DocumentTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VerificationDocuments_RenterIdentityVerifications_IdentityV~",
                        column: x => x.IdentityVerificationId,
                        principalSchema: "tms",
                        principalTable: "RenterIdentityVerifications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VerificationDocuments_Riders_RenterId",
                        column: x => x.RenterId,
                        principalSchema: "tms",
                        principalTable: "Riders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DriverPayouts",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DriverId = table.Column<Guid>(type: "uuid", nullable: false),
                    Month = table.Column<int>(type: "integer", nullable: false),
                    Year = table.Column<int>(type: "integer", nullable: false),
                    OtherDeduction = table.Column<decimal>(type: "numeric", nullable: false),
                    OtherPayble = table.Column<decimal>(type: "numeric", nullable: false),
                    DueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    PaidDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ConfirmedPaidAmount = table.Column<decimal>(type: "numeric", nullable: false),
                    Mode = table.Column<int>(type: "integer", nullable: false),
                    PayoutStatus = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    IdempotencyKey = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    ExternalPaymentRef = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ExternalVoucherRef = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ExternalPayslipRef = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    Remark = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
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
                    table.PrimaryKey("PK_DriverPayouts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DriverPayouts_Drivers_DriverId",
                        column: x => x.DriverId,
                        principalSchema: "tms",
                        principalTable: "Drivers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InspectionHeadFuelTypes",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    VehicleInspectionHeadId = table.Column<int>(type: "integer", nullable: false),
                    FuelTypeId = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_InspectionHeadFuelTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InspectionHeadFuelTypes_FuelTypes_FuelTypeId",
                        column: x => x.FuelTypeId,
                        principalSchema: "tms",
                        principalTable: "FuelTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InspectionHeadFuelTypes_VehicleInspectionHeads_VehicleInspe~",
                        column: x => x.VehicleInspectionHeadId,
                        principalSchema: "tms",
                        principalTable: "VehicleInspectionHeads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RentalVehicleModels",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    VehicleModelId = table.Column<int>(type: "integer", nullable: false),
                    RentalName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Category = table.Column<int>(type: "integer", nullable: false),
                    DefaultSecurityDeposit = table.Column<decimal>(type: "numeric", nullable: false),
                    Seats = table.Column<int>(type: "integer", nullable: true),
                    FuelType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Transmission = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    HasAc = table.Column<bool>(type: "boolean", nullable: false),
                    HasIot = table.Column<bool>(type: "boolean", nullable: false),
                    RequiresDriver = table.Column<bool>(type: "boolean", nullable: false),
                    LuggageCapacity = table.Column<int>(type: "integer", nullable: true),
                    ImageUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Features = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_RentalVehicleModels", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RentalVehicleModels_VehicleModels_VehicleModelId",
                        column: x => x.VehicleModelId,
                        principalSchema: "tms",
                        principalTable: "VehicleModels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Vehicles",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ContractorId = table.Column<Guid>(type: "uuid", nullable: true),
                    ContractTypeId = table.Column<int>(type: "integer", nullable: true),
                    ContractAmount = table.Column<decimal>(type: "numeric", nullable: false),
                    ManagerExternalSubject = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    InspectionFrequency = table.Column<int>(type: "integer", nullable: true),
                    LastInspectionDate = table.Column<DateOnly>(type: "date", nullable: true),
                    LastServiceDate = table.Column<DateOnly>(type: "date", nullable: true),
                    IsUnderInspection = table.Column<bool>(type: "boolean", nullable: false),
                    IsUnderService = table.Column<bool>(type: "boolean", nullable: false),
                    VehicleStatus = table.Column<int>(type: "integer", nullable: true),
                    VehicleNo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    RegistrationValidity = table.Column<DateOnly>(type: "date", nullable: false),
                    ModelId = table.Column<int>(type: "integer", nullable: false),
                    FuelTypeId = table.Column<int>(type: "integer", nullable: false),
                    Mileage = table.Column<double>(type: "double precision", nullable: false),
                    MileageType = table.Column<int>(type: "integer", nullable: true),
                    PlanId = table.Column<int>(type: "integer", nullable: true),
                    TripSheetLineTypeId = table.Column<int>(type: "integer", nullable: true),
                    InsuranceNo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    InsuranceValidity = table.Column<DateOnly>(type: "date", nullable: false),
                    InsuranceCompanyId = table.Column<int>(type: "integer", nullable: true),
                    InsuranceTypeId = table.Column<int>(type: "integer", nullable: true),
                    RegistrationDocumentId = table.Column<int>(type: "integer", nullable: true),
                    InsuranceDocumentId = table.Column<int>(type: "integer", nullable: true),
                    IsDriveByOwner = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("PK_Vehicles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Vehicles_ContractTypes_ContractTypeId",
                        column: x => x.ContractTypeId,
                        principalSchema: "tms",
                        principalTable: "ContractTypes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Vehicles_FuelTypes_FuelTypeId",
                        column: x => x.FuelTypeId,
                        principalSchema: "tms",
                        principalTable: "FuelTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Vehicles_InsuranceCompanies_InsuranceCompanyId",
                        column: x => x.InsuranceCompanyId,
                        principalSchema: "tms",
                        principalTable: "InsuranceCompanies",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Vehicles_InsuranceTypes_InsuranceTypeId",
                        column: x => x.InsuranceTypeId,
                        principalSchema: "tms",
                        principalTable: "InsuranceTypes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Vehicles_TripSheetLineTypes_TripSheetLineTypeId",
                        column: x => x.TripSheetLineTypeId,
                        principalSchema: "tms",
                        principalTable: "TripSheetLineTypes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Vehicles_VehicleContractors_ContractorId",
                        column: x => x.ContractorId,
                        principalSchema: "tms",
                        principalTable: "VehicleContractors",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Vehicles_VehicleModels_ModelId",
                        column: x => x.ModelId,
                        principalSchema: "tms",
                        principalTable: "VehicleModels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Vehicles_VehiclePayoutPlans_PlanId",
                        column: x => x.PlanId,
                        principalSchema: "tms",
                        principalTable: "VehiclePayoutPlans",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DriverPayoutDetails",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PayoutId = table.Column<int>(type: "integer", nullable: false),
                    PayoutHeadId = table.Column<int>(type: "integer", nullable: false),
                    DueAmount = table.Column<decimal>(type: "numeric", nullable: false),
                    TaxDeduction = table.Column<decimal>(type: "numeric", nullable: false),
                    NetAmount = table.Column<decimal>(type: "numeric", nullable: false),
                    BasisValue = table.Column<decimal>(type: "numeric", nullable: true),
                    BasisUnit = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Remark = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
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
                    table.PrimaryKey("PK_DriverPayoutDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DriverPayoutDetails_DriverPayoutHeads_PayoutHeadId",
                        column: x => x.PayoutHeadId,
                        principalSchema: "tms",
                        principalTable: "DriverPayoutHeads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DriverPayoutDetails_DriverPayouts_PayoutId",
                        column: x => x.PayoutId,
                        principalSchema: "tms",
                        principalTable: "DriverPayouts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RentalPlans",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    VehicleModelId = table.Column<int>(type: "integer", nullable: false),
                    PlanType = table.Column<int>(type: "integer", nullable: false),
                    Duration = table.Column<int>(type: "integer", nullable: false),
                    Rate = table.Column<decimal>(type: "numeric", nullable: false),
                    SecurityDeposit = table.Column<decimal>(type: "numeric", nullable: false),
                    IncludedMileageKm = table.Column<int>(type: "integer", nullable: true),
                    ExcessMileageRate = table.Column<decimal>(type: "numeric", nullable: true),
                    IncludesDriver = table.Column<bool>(type: "boolean", nullable: false),
                    EnergyIncluded = table.Column<bool>(type: "boolean", nullable: false),
                    IncludesMaintenance = table.Column<bool>(type: "boolean", nullable: false),
                    IncludesInsurance = table.Column<bool>(type: "boolean", nullable: false),
                    EarlyTerminationFeePct = table.Column<decimal>(type: "numeric", nullable: true),
                    MaxLeaseMonths = table.Column<int>(type: "integer", nullable: true),
                    MinLeaseMonths = table.Column<int>(type: "integer", nullable: true),
                    CurrencyCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    LateFeeRatePerDay = table.Column<decimal>(type: "numeric", nullable: false),
                    LateFeeGraceDays = table.Column<int>(type: "integer", nullable: false),
                    LateFeeCapAmount = table.Column<decimal>(type: "numeric", nullable: true),
                    InstallmentGenerationMode = table.Column<int>(type: "integer", nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    RentalVehicleModelId = table.Column<int>(type: "integer", nullable: true),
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
                    table.PrimaryKey("PK_RentalPlans", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RentalPlans_RentalVehicleModels_RentalVehicleModelId",
                        column: x => x.RentalVehicleModelId,
                        principalSchema: "tms",
                        principalTable: "RentalVehicleModels",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RentalPlans_VehicleModels_VehicleModelId",
                        column: x => x.VehicleModelId,
                        principalSchema: "tms",
                        principalTable: "VehicleModels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TripSheets",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TrackerNo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    DriverId = table.Column<Guid>(type: "uuid", nullable: false),
                    VehicleId = table.Column<int>(type: "integer", nullable: false),
                    OperatorId = table.Column<int>(type: "integer", nullable: false),
                    TravelCharges = table.Column<decimal>(type: "numeric", nullable: false),
                    FromDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    TillDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    FromMeterReading = table.Column<double>(type: "double precision", nullable: false),
                    TillMeterReading = table.Column<double>(type: "double precision", nullable: false),
                    TravelDistance = table.Column<double>(type: "double precision", nullable: false),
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
                    table.PrimaryKey("PK_TripSheets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TripSheets_Drivers_DriverId",
                        column: x => x.DriverId,
                        principalSchema: "tms",
                        principalTable: "Drivers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TripSheets_RideServiceProviders_OperatorId",
                        column: x => x.OperatorId,
                        principalSchema: "tms",
                        principalTable: "RideServiceProviders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TripSheets_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalSchema: "tms",
                        principalTable: "Vehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VehicleAssignments",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    VehicleId = table.Column<int>(type: "integer", nullable: false),
                    DriverId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsDirectRider = table.Column<bool>(type: "boolean", nullable: false),
                    HasRideProvider = table.Column<bool>(type: "boolean", nullable: false),
                    TransportShiftId = table.Column<int>(type: "integer", nullable: false),
                    ValidFrom = table.Column<DateOnly>(type: "date", nullable: false),
                    ValidTill = table.Column<DateOnly>(type: "date", nullable: false),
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
                    table.PrimaryKey("PK_VehicleAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VehicleAssignments_Drivers_DriverId",
                        column: x => x.DriverId,
                        principalSchema: "tms",
                        principalTable: "Drivers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VehicleAssignments_TransportShifts_TransportShiftId",
                        column: x => x.TransportShiftId,
                        principalSchema: "tms",
                        principalTable: "TransportShifts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VehicleAssignments_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalSchema: "tms",
                        principalTable: "Vehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VehicleCertifications",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    VehicleId = table.Column<int>(type: "integer", nullable: false),
                    CertificateTypeId = table.Column<int>(type: "integer", nullable: false),
                    CertificateDocumentId = table.Column<int>(type: "integer", nullable: true),
                    ValidityFrom = table.Column<DateOnly>(type: "date", nullable: false),
                    ValidityTill = table.Column<DateOnly>(type: "date", nullable: false),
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
                    table.PrimaryKey("PK_VehicleCertifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VehicleCertifications_VehicleCertificateTypes_CertificateTy~",
                        column: x => x.CertificateTypeId,
                        principalSchema: "tms",
                        principalTable: "VehicleCertificateTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VehicleCertifications_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalSchema: "tms",
                        principalTable: "Vehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VehicleInspections",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    VehicleId = table.Column<int>(type: "integer", nullable: false),
                    DueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    InspectorExternalSubject = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    InspectionStatus = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_VehicleInspections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VehicleInspections_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalSchema: "tms",
                        principalTable: "Vehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VehicleInspectionSchedules",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    InspectionHeadId = table.Column<int>(type: "integer", nullable: false),
                    VehicleId = table.Column<int>(type: "integer", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric", nullable: false),
                    DueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ServiceProvider = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    ExternalPartyRef = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    BillDocId = table.Column<int>(type: "integer", nullable: true),
                    Mode = table.Column<int>(type: "integer", nullable: false),
                    ExternalPaymentRef = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ExternalVoucherRef = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ServiceStatus = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_VehicleInspectionSchedules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VehicleInspectionSchedules_VehicleInspectionHeads_Inspectio~",
                        column: x => x.InspectionHeadId,
                        principalSchema: "tms",
                        principalTable: "VehicleInspectionHeads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VehicleInspectionSchedules_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalSchema: "tms",
                        principalTable: "Vehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VehicleOperators",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    VehicleId = table.Column<int>(type: "integer", nullable: false),
                    OpearatorId = table.Column<int>(type: "integer", nullable: false),
                    ValidFrom = table.Column<DateOnly>(type: "date", nullable: false),
                    ValidTill = table.Column<DateOnly>(type: "date", nullable: false),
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
                    table.PrimaryKey("PK_VehicleOperators", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VehicleOperators_RideServiceProviders_OpearatorId",
                        column: x => x.OpearatorId,
                        principalSchema: "tms",
                        principalTable: "RideServiceProviders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VehicleOperators_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalSchema: "tms",
                        principalTable: "Vehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VehiclePayouts",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    VehicleId = table.Column<int>(type: "integer", nullable: false),
                    Month = table.Column<int>(type: "integer", nullable: false),
                    Year = table.Column<int>(type: "integer", nullable: false),
                    DueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    OtherDeduction = table.Column<decimal>(type: "numeric", nullable: false),
                    OtherPayble = table.Column<decimal>(type: "numeric", nullable: false),
                    PaidDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ConfirmedPaidAmount = table.Column<decimal>(type: "numeric", nullable: false),
                    Mode = table.Column<int>(type: "integer", nullable: false),
                    PayoutStatus = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    IdempotencyKey = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    ExternalPaymentRef = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ExternalVoucherRef = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ExternalPayslipRef = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    Remark = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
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
                    table.PrimaryKey("PK_VehiclePayouts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VehiclePayouts_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalSchema: "tms",
                        principalTable: "Vehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RideBookings",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RiderId = table.Column<Guid>(type: "uuid", nullable: false),
                    CustomerId = table.Column<Guid>(type: "uuid", nullable: true),
                    ParentId = table.Column<int>(type: "integer", nullable: true),
                    BookingTypeId = table.Column<int>(type: "integer", nullable: false),
                    TripSheetId = table.Column<int>(type: "integer", nullable: true),
                    BookingDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    TravelDateFrom = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    TravelDateTo = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    LocationFrom = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    LocationTo = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    TravelDistance = table.Column<double>(type: "double precision", nullable: false),
                    IncludeRoundTrip = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("PK_RideBookings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RideBookings_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalSchema: "tms",
                        principalTable: "Customers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RideBookings_RideBookingTypes_BookingTypeId",
                        column: x => x.BookingTypeId,
                        principalSchema: "tms",
                        principalTable: "RideBookingTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RideBookings_RideBookings_ParentId",
                        column: x => x.ParentId,
                        principalSchema: "tms",
                        principalTable: "RideBookings",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RideBookings_Riders_RiderId",
                        column: x => x.RiderId,
                        principalSchema: "tms",
                        principalTable: "Riders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RideBookings_TripSheets_TripSheetId",
                        column: x => x.TripSheetId,
                        principalSchema: "tms",
                        principalTable: "TripSheets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "TripSheetLines",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TripSheetId = table.Column<int>(type: "integer", nullable: false),
                    TripSheetLineHeadId = table.Column<int>(type: "integer", nullable: false),
                    MeasurementValue = table.Column<double>(type: "double precision", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric", nullable: false),
                    BillDocId = table.Column<int>(type: "integer", nullable: true),
                    ApprovalStatus = table.Column<string>(type: "text", nullable: true),
                    ApprovalDate = table.Column<DateOnly>(type: "date", nullable: false),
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
                    table.PrimaryKey("PK_TripSheetLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TripSheetLines_TripSheetLineHeads_TripSheetLineHeadId",
                        column: x => x.TripSheetLineHeadId,
                        principalSchema: "tms",
                        principalTable: "TripSheetLineHeads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TripSheetLines_TripSheets_TripSheetId",
                        column: x => x.TripSheetId,
                        principalSchema: "tms",
                        principalTable: "TripSheets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VehicleInspectionDetails",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    InspectionId = table.Column<int>(type: "integer", nullable: false),
                    InspectionHeadId = table.Column<int>(type: "integer", nullable: false),
                    InspectionScheduleId = table.Column<int>(type: "integer", nullable: true),
                    RateInspection = table.Column<int>(type: "integer", nullable: true),
                    IsInspected = table.Column<bool>(type: "boolean", nullable: false),
                    InspectionStatus = table.Column<int>(type: "integer", nullable: false),
                    IsRepairRequired = table.Column<bool>(type: "boolean", nullable: false),
                    Remark = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("PK_VehicleInspectionDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VehicleInspectionDetails_VehicleInspectionHeads_InspectionH~",
                        column: x => x.InspectionHeadId,
                        principalSchema: "tms",
                        principalTable: "VehicleInspectionHeads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VehicleInspectionDetails_VehicleInspectionSchedules_Inspect~",
                        column: x => x.InspectionScheduleId,
                        principalSchema: "tms",
                        principalTable: "VehicleInspectionSchedules",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_VehicleInspectionDetails_VehicleInspections_InspectionId",
                        column: x => x.InspectionId,
                        principalSchema: "tms",
                        principalTable: "VehicleInspections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VehiclePayoutDetails",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PayoutId = table.Column<int>(type: "integer", nullable: false),
                    PayoutHeadId = table.Column<int>(type: "integer", nullable: false),
                    DueAmount = table.Column<decimal>(type: "numeric", nullable: false),
                    TaxDeduction = table.Column<decimal>(type: "numeric", nullable: false),
                    NetAmount = table.Column<decimal>(type: "numeric", nullable: false),
                    BasisValue = table.Column<decimal>(type: "numeric", nullable: true),
                    BasisUnit = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Remark = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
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
                    table.PrimaryKey("PK_VehiclePayoutDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VehiclePayoutDetails_VehiclePayoutHeads_PayoutHeadId",
                        column: x => x.PayoutHeadId,
                        principalSchema: "tms",
                        principalTable: "VehiclePayoutHeads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VehiclePayoutDetails_VehiclePayouts_PayoutId",
                        column: x => x.PayoutId,
                        principalSchema: "tms",
                        principalTable: "VehiclePayouts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Bookings",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BookingRef = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    IdempotencyKey = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    RiderId = table.Column<Guid>(type: "uuid", nullable: false),
                    CustomerId = table.Column<Guid>(type: "uuid", nullable: true),
                    BookingTypeId = table.Column<int>(type: "integer", nullable: false),
                    VehicleId = table.Column<int>(type: "integer", nullable: true),
                    RentalAgreementId = table.Column<int>(type: "integer", nullable: true),
                    RideBookingId = table.Column<int>(type: "integer", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    LocationFrom = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    LocationTo = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    BookingDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    StartAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    EndAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    PickupLocationId = table.Column<int>(type: "integer", nullable: true),
                    DropoffLocationId = table.Column<int>(type: "integer", nullable: true),
                    TravelDistance = table.Column<double>(type: "double precision", nullable: false),
                    IsRoundTrip = table.Column<bool>(type: "boolean", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric", nullable: false),
                    CurrencyCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    PaymentStatus = table.Column<int>(type: "integer", nullable: false),
                    ConfirmationCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    SourceChannel = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    SourceReference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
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
                    table.PrimaryKey("PK_Bookings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bookings_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalSchema: "tms",
                        principalTable: "Customers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Bookings_RideBookingTypes_BookingTypeId",
                        column: x => x.BookingTypeId,
                        principalSchema: "tms",
                        principalTable: "RideBookingTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Bookings_RideBookings_RideBookingId",
                        column: x => x.RideBookingId,
                        principalSchema: "tms",
                        principalTable: "RideBookings",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Bookings_Riders_RiderId",
                        column: x => x.RiderId,
                        principalSchema: "tms",
                        principalTable: "Riders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Bookings_ServiceLocations_DropoffLocationId",
                        column: x => x.DropoffLocationId,
                        principalSchema: "tms",
                        principalTable: "ServiceLocations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Bookings_ServiceLocations_PickupLocationId",
                        column: x => x.PickupLocationId,
                        principalSchema: "tms",
                        principalTable: "ServiceLocations",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "IoTEvents",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EventRef = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    VehicleId = table.Column<int>(type: "integer", nullable: true),
                    IotDeviceId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    EventType = table.Column<int>(type: "integer", nullable: false),
                    EventData = table.Column<string>(type: "text", nullable: false),
                    ReceivedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ProcessedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    IsProcessed = table.Column<bool>(type: "boolean", nullable: false),
                    CorrelationId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    HandledBy = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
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
                    table.PrimaryKey("PK_IoTEvents", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RentalAgreements",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    AgreementRef = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    AgreementType = table.Column<int>(type: "integer", nullable: false),
                    CustomerType = table.Column<int>(type: "integer", nullable: false),
                    RenterId = table.Column<Guid>(type: "uuid", nullable: false),
                    RentalVehicleModelId = table.Column<int>(type: "integer", nullable: false),
                    RentalPlanId = table.Column<int>(type: "integer", nullable: true),
                    Duration = table.Column<int>(type: "integer", nullable: false),
                    DurationUnit = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Rate = table.Column<decimal>(type: "numeric", nullable: false),
                    SecurityDeposit = table.Column<decimal>(type: "numeric", nullable: false),
                    TotalPayable = table.Column<decimal>(type: "numeric", nullable: false),
                    TermsAccepted = table.Column<bool>(type: "boolean", nullable: false),
                    CurrencyCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    PaymentStatus = table.Column<int>(type: "integer", nullable: false),
                    TransactionId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    AgreementStatus = table.Column<int>(type: "integer", nullable: false),
                    InstallmentGenerationMode = table.Column<int>(type: "integer", nullable: false),
                    AllottedVehicleId = table.Column<int>(type: "integer", nullable: true),
                    AllottedRegNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    AllottedFleetCode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    AssignedDriverId = table.Column<Guid>(type: "uuid", nullable: true),
                    PickupLocationId = table.Column<int>(type: "integer", nullable: true),
                    DropoffLocationId = table.Column<int>(type: "integer", nullable: true),
                    PickupAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    DropoffAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    AgreementDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    StartAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ExpiryAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CompletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    AllotmentPhotos = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    AllotmentCondition = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ExchangeHistory = table.Column<string>(type: "text", nullable: true),
                    RemindersSent = table.Column<string>(type: "text", nullable: true),
                    IotEvents = table.Column<string>(type: "text", nullable: true),
                    TerminationDetails = table.Column<string>(type: "jsonb", nullable: true),
                    EarlyTerminationFeePct = table.Column<decimal>(type: "numeric", nullable: true),
                    TerminationReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    TerminationFeeAmount = table.Column<decimal>(type: "numeric", nullable: true),
                    TerminatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LateFeeAccrued = table.Column<decimal>(type: "numeric", nullable: false),
                    DepositRefundStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    IncludedMileageKm = table.Column<int>(type: "integer", nullable: true),
                    ExcessMileageRate = table.Column<decimal>(type: "numeric", nullable: true),
                    TotalMileageUsedKm = table.Column<int>(type: "integer", nullable: true),
                    PickupOdometerKm = table.Column<int>(type: "integer", nullable: true),
                    DropoffOdometerKm = table.Column<int>(type: "integer", nullable: true),
                    PickupFuelLevelPct = table.Column<int>(type: "integer", nullable: true),
                    DropoffFuelLevelPct = table.Column<int>(type: "integer", nullable: true),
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
                    table.PrimaryKey("PK_RentalAgreements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RentalAgreements_RentalPlans_RentalPlanId",
                        column: x => x.RentalPlanId,
                        principalSchema: "tms",
                        principalTable: "RentalPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_RentalAgreements_RentalVehicleModels_RentalVehicleModelId",
                        column: x => x.RentalVehicleModelId,
                        principalSchema: "tms",
                        principalTable: "RentalVehicleModels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RentalAgreements_Riders_RenterId",
                        column: x => x.RenterId,
                        principalSchema: "tms",
                        principalTable: "Riders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RentalAgreements_ServiceLocations_DropoffLocationId",
                        column: x => x.DropoffLocationId,
                        principalSchema: "tms",
                        principalTable: "ServiceLocations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_RentalAgreements_ServiceLocations_PickupLocationId",
                        column: x => x.PickupLocationId,
                        principalSchema: "tms",
                        principalTable: "ServiceLocations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "RentalRecharges",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RechargeRef = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    AgreementId = table.Column<int>(type: "integer", nullable: false),
                    RenterId = table.Column<Guid>(type: "uuid", nullable: false),
                    Duration = table.Column<int>(type: "integer", nullable: false),
                    DurationUnit = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Amount = table.Column<decimal>(type: "numeric", nullable: false),
                    PreviousExpiryAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    NewExpiryAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UnblockedVehicle = table.Column<bool>(type: "boolean", nullable: false),
                    TransactionId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    PaymentStatus = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_RentalRecharges", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RentalRecharges_RentalAgreements_AgreementId",
                        column: x => x.AgreementId,
                        principalSchema: "tms",
                        principalTable: "RentalAgreements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RentalRecharges_Riders_RenterId",
                        column: x => x.RenterId,
                        principalSchema: "tms",
                        principalTable: "Riders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RentalVehicles",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    VehicleId = table.Column<int>(type: "integer", nullable: true),
                    RentalVehicleModelId = table.Column<int>(type: "integer", nullable: false),
                    ServiceLocationId = table.Column<int>(type: "integer", nullable: false),
                    FleetCode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    RegistrationNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    OdometerKm = table.Column<int>(type: "integer", nullable: false),
                    BatteryHealthPct = table.Column<int>(type: "integer", nullable: true),
                    FuelLevelPct = table.Column<int>(type: "integer", nullable: true),
                    IotDeviceId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    IotState = table.Column<int>(type: "integer", nullable: false),
                    FleetStatus = table.Column<int>(type: "integer", nullable: false),
                    ConditionNotes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Photos = table.Column<string>(type: "text", nullable: true),
                    AssignedRenterId = table.Column<Guid>(type: "uuid", nullable: true),
                    ActiveAgreementId = table.Column<int>(type: "integer", nullable: true),
                    LastMaintenanceDate = table.Column<DateOnly>(type: "date", nullable: true),
                    NextMaintenanceDate = table.Column<DateOnly>(type: "date", nullable: true),
                    InsuranceExpiryDate = table.Column<DateOnly>(type: "date", nullable: true),
                    RegistrationExpiryDate = table.Column<DateOnly>(type: "date", nullable: true),
                    PermitExpiryDate = table.Column<DateOnly>(type: "date", nullable: true),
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
                    table.PrimaryKey("PK_RentalVehicles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RentalVehicles_RentalAgreements_ActiveAgreementId",
                        column: x => x.ActiveAgreementId,
                        principalSchema: "tms",
                        principalTable: "RentalAgreements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_RentalVehicles_RentalVehicleModels_RentalVehicleModelId",
                        column: x => x.RentalVehicleModelId,
                        principalSchema: "tms",
                        principalTable: "RentalVehicleModels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RentalVehicles_Riders_AssignedRenterId",
                        column: x => x.AssignedRenterId,
                        principalSchema: "tms",
                        principalTable: "Riders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_RentalVehicles_ServiceLocations_ServiceLocationId",
                        column: x => x.ServiceLocationId,
                        principalSchema: "tms",
                        principalTable: "ServiceLocations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RentalVehicles_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalSchema: "tms",
                        principalTable: "Vehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "RentalDamages",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DamageRef = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    AgreementId = table.Column<int>(type: "integer", nullable: false),
                    RenterId = table.Column<Guid>(type: "uuid", nullable: false),
                    VehicleId = table.Column<int>(type: "integer", nullable: false),
                    Source = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Category = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Photos = table.Column<string>(type: "text", nullable: true),
                    DamageAmount = table.Column<decimal>(type: "numeric", nullable: false),
                    RecoveryAmount = table.Column<decimal>(type: "numeric", nullable: false),
                    PaidAmount = table.Column<decimal>(type: "numeric", nullable: false),
                    OutstandingAmount = table.Column<decimal>(type: "numeric", nullable: false),
                    SettlementStatus = table.Column<int>(type: "integer", nullable: false),
                    AuthorizedBy = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    AdminNotes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    InspectionId = table.Column<int>(type: "integer", nullable: true),
                    SettledAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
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
                    table.PrimaryKey("PK_RentalDamages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RentalDamages_RentalAgreements_AgreementId",
                        column: x => x.AgreementId,
                        principalSchema: "tms",
                        principalTable: "RentalAgreements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RentalDamages_RentalVehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalSchema: "tms",
                        principalTable: "RentalVehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RentalDamages_Riders_RenterId",
                        column: x => x.RenterId,
                        principalSchema: "tms",
                        principalTable: "Riders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VehicleExchanges",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ExchangeRef = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    AgreementId = table.Column<int>(type: "integer", nullable: false),
                    RenterId = table.Column<Guid>(type: "uuid", nullable: false),
                    FromVehicleId = table.Column<int>(type: "integer", nullable: false),
                    ToVehicleId = table.Column<int>(type: "integer", nullable: false),
                    Reason = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ExchangedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    FromOdometerKm = table.Column<int>(type: "integer", nullable: true),
                    ToOdometerKm = table.Column<int>(type: "integer", nullable: true),
                    FromConditionNotes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ToConditionNotes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Photos = table.Column<string>(type: "text", nullable: true),
                    DamageRaised = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("PK_VehicleExchanges", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VehicleExchanges_RentalAgreements_AgreementId",
                        column: x => x.AgreementId,
                        principalSchema: "tms",
                        principalTable: "RentalAgreements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VehicleExchanges_RentalVehicles_FromVehicleId",
                        column: x => x.FromVehicleId,
                        principalSchema: "tms",
                        principalTable: "RentalVehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VehicleExchanges_RentalVehicles_ToVehicleId",
                        column: x => x.ToVehicleId,
                        principalSchema: "tms",
                        principalTable: "RentalVehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VehicleExchanges_Riders_RenterId",
                        column: x => x.RenterId,
                        principalSchema: "tms",
                        principalTable: "Riders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RentalPayments",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TransactionId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    IdempotencyKey = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    RenterId = table.Column<Guid>(type: "uuid", nullable: false),
                    VehicleNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    Mode = table.Column<int>(type: "integer", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    ReferenceId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    VerifiedServerSide = table.Column<bool>(type: "boolean", nullable: false),
                    GatewayResponse = table.Column<string>(type: "text", nullable: true),
                    ExternalPaymentRef = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ExternalVoucherRef = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ExternalInvoiceId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ProcessedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    RentalAgreementId = table.Column<int>(type: "integer", nullable: true),
                    RentalDamageId = table.Column<int>(type: "integer", nullable: true),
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
                    table.PrimaryKey("PK_RentalPayments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RentalPayments_RentalAgreements_RentalAgreementId",
                        column: x => x.RentalAgreementId,
                        principalSchema: "tms",
                        principalTable: "RentalAgreements",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RentalPayments_RentalDamages_RentalDamageId",
                        column: x => x.RentalDamageId,
                        principalSchema: "tms",
                        principalTable: "RentalDamages",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RentalPayments_Riders_RenterId",
                        column: x => x.RenterId,
                        principalSchema: "tms",
                        principalTable: "Riders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_ChangedAt",
                schema: "tms",
                table: "AuditLogs",
                column: "ChangedAt");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_OrgUnitId_OrgBranchId_EntityType_EntityId",
                schema: "tms",
                table: "AuditLogs",
                columns: new[] { "OrgUnitId", "OrgBranchId", "EntityType", "EntityId" });

            migrationBuilder.CreateIndex(
                name: "IX_AutomationJobs_BusinessDate_Status",
                schema: "tms",
                table: "AutomationJobs",
                columns: new[] { "BusinessDate", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_AutomationJobs_OrgUnitId_OrgBranchId_WorkerName_Status",
                schema: "tms",
                table: "AutomationJobs",
                columns: new[] { "OrgUnitId", "OrgBranchId", "WorkerName", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_BookingTypeId",
                schema: "tms",
                table: "Bookings",
                column: "BookingTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_CustomerId",
                schema: "tms",
                table: "Bookings",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_DropoffLocationId",
                schema: "tms",
                table: "Bookings",
                column: "DropoffLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_IdempotencyKey",
                schema: "tms",
                table: "Bookings",
                column: "IdempotencyKey",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_OrgUnitId_OrgBranchId_Status",
                schema: "tms",
                table: "Bookings",
                columns: new[] { "OrgUnitId", "OrgBranchId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_PickupLocationId",
                schema: "tms",
                table: "Bookings",
                column: "PickupLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_RentalAgreementId",
                schema: "tms",
                table: "Bookings",
                column: "RentalAgreementId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_RideBookingId",
                schema: "tms",
                table: "Bookings",
                column: "RideBookingId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_RiderId_BookingDate",
                schema: "tms",
                table: "Bookings",
                columns: new[] { "RiderId", "BookingDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_VehicleId",
                schema: "tms",
                table: "Bookings",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractTypes_OrgUnitId_Code",
                schema: "tms",
                table: "ContractTypes",
                columns: new[] { "OrgUnitId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CustomerActivities_CustomerId",
                schema: "tms",
                table: "CustomerActivities",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_DistributedLocks_LockedUntil",
                schema: "tms",
                table: "DistributedLocks",
                column: "LockedUntil");

            migrationBuilder.CreateIndex(
                name: "IX_DistributedLocks_Resource",
                schema: "tms",
                table: "DistributedLocks",
                column: "Resource",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DriverPayoutDetails_PayoutHeadId",
                schema: "tms",
                table: "DriverPayoutDetails",
                column: "PayoutHeadId");

            migrationBuilder.CreateIndex(
                name: "IX_DriverPayoutDetails_PayoutId",
                schema: "tms",
                table: "DriverPayoutDetails",
                column: "PayoutId");

            migrationBuilder.CreateIndex(
                name: "IX_DriverPayoutHeads_OrgUnitId_Code",
                schema: "tms",
                table: "DriverPayoutHeads",
                columns: new[] { "OrgUnitId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DriverPayoutPlanHeads_HeadId",
                schema: "tms",
                table: "DriverPayoutPlanHeads",
                column: "HeadId");

            migrationBuilder.CreateIndex(
                name: "IX_DriverPayoutPlanHeads_PlanId",
                schema: "tms",
                table: "DriverPayoutPlanHeads",
                column: "PlanId");

            migrationBuilder.CreateIndex(
                name: "IX_DriverPayoutPlans_OrgUnitId_Code",
                schema: "tms",
                table: "DriverPayoutPlans",
                columns: new[] { "OrgUnitId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DriverPayouts_DriverId",
                schema: "tms",
                table: "DriverPayouts",
                column: "DriverId");

            migrationBuilder.CreateIndex(
                name: "IX_Drivers_LicenseTypeId",
                schema: "tms",
                table: "Drivers",
                column: "LicenseTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Drivers_PlanId",
                schema: "tms",
                table: "Drivers",
                column: "PlanId");

            migrationBuilder.CreateIndex(
                name: "IX_Drivers_ShiftId",
                schema: "tms",
                table: "Drivers",
                column: "ShiftId");

            migrationBuilder.CreateIndex(
                name: "IX_FuelTypes_OrgUnitId_Code",
                schema: "tms",
                table: "FuelTypes",
                columns: new[] { "OrgUnitId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InboxMessages_Reclaim",
                schema: "tms",
                table: "InboxMessages",
                columns: new[] { "Status", "LockedUntil" });

            migrationBuilder.CreateIndex(
                name: "UX_InboxMessages_Dedup",
                schema: "tms",
                table: "InboxMessages",
                columns: new[] { "OrgUnitId", "OrgBranchId", "MessageId", "Consumer" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InspectionHeadFuelTypes_FuelTypeId",
                schema: "tms",
                table: "InspectionHeadFuelTypes",
                column: "FuelTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_InspectionHeadFuelTypes_VehicleInspectionHeadId_FuelTypeId",
                schema: "tms",
                table: "InspectionHeadFuelTypes",
                columns: new[] { "VehicleInspectionHeadId", "FuelTypeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InsuranceCompanies_OrgUnitId_Code_CountryId",
                schema: "tms",
                table: "InsuranceCompanies",
                columns: new[] { "OrgUnitId", "Code", "CountryId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InsuranceTypes_OrgUnitId_Code",
                schema: "tms",
                table: "InsuranceTypes",
                columns: new[] { "OrgUnitId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_IoTEvents_EventRef",
                schema: "tms",
                table: "IoTEvents",
                column: "EventRef",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_IoTEvents_OrgUnitId_OrgBranchId_EventType_ReceivedAt",
                schema: "tms",
                table: "IoTEvents",
                columns: new[] { "OrgUnitId", "OrgBranchId", "EventType", "ReceivedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_IoTEvents_VehicleId_IsProcessed",
                schema: "tms",
                table: "IoTEvents",
                columns: new[] { "VehicleId", "IsProcessed" });

            migrationBuilder.CreateIndex(
                name: "IX_LicenseTypes_OrgUnitId_Code_CountryId",
                schema: "tms",
                table: "LicenseTypes",
                columns: new[] { "OrgUnitId", "Code", "CountryId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MessageRoutes_Resolve",
                schema: "tms",
                table: "MessageRoutes",
                columns: new[] { "MessageType", "Direction", "Enabled" });

            migrationBuilder.CreateIndex(
                name: "IX_MetricUnitTypes_OrgUnitId_Code",
                schema: "tms",
                table: "MetricUnitTypes",
                columns: new[] { "OrgUnitId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrgBranches_OrgUnitId_OrgBranchIdRef",
                schema: "tms",
                table: "OrgBranches",
                columns: new[] { "OrgUnitId", "OrgBranchIdRef" },
                unique: true,
                filter: "\"IsDeleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_OrgMembers_OrgUserId_OrgUnitId",
                schema: "tms",
                table: "OrgMembers",
                columns: new[] { "OrgUserId", "OrgUnitId" },
                unique: true,
                filter: "\"IsDeleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_OrgUnits_OrgIdRef",
                schema: "tms",
                table: "OrgUnits",
                column: "OrgIdRef",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrgUsers_ExternalUserRef",
                schema: "tms",
                table: "OrgUsers",
                column: "ExternalUserRef",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OutboxMessages_ClaimPending",
                schema: "tms",
                table: "OutboxMessages",
                columns: new[] { "Status", "NextRetryAt", "LockedUntil", "Priority", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_OutboxMessages_Destination",
                schema: "tms",
                table: "OutboxMessages",
                column: "Destination");

            migrationBuilder.CreateIndex(
                name: "UX_OutboxMessages_IdempotencyKey",
                schema: "tms",
                table: "OutboxMessages",
                column: "IdempotencyKey",
                unique: true,
                filter: "\"IdempotencyKey\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RentalAgreements_AllottedVehicleId",
                schema: "tms",
                table: "RentalAgreements",
                column: "AllottedVehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_RentalAgreements_DropoffLocationId",
                schema: "tms",
                table: "RentalAgreements",
                column: "DropoffLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_RentalAgreements_PickupLocationId",
                schema: "tms",
                table: "RentalAgreements",
                column: "PickupLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_RentalAgreements_RentalPlanId",
                schema: "tms",
                table: "RentalAgreements",
                column: "RentalPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_RentalAgreements_RentalVehicleModelId",
                schema: "tms",
                table: "RentalAgreements",
                column: "RentalVehicleModelId");

            migrationBuilder.CreateIndex(
                name: "IX_RentalAgreements_RenterId",
                schema: "tms",
                table: "RentalAgreements",
                column: "RenterId");

            migrationBuilder.CreateIndex(
                name: "IX_RentalDamages_AgreementId",
                schema: "tms",
                table: "RentalDamages",
                column: "AgreementId");

            migrationBuilder.CreateIndex(
                name: "IX_RentalDamages_RenterId",
                schema: "tms",
                table: "RentalDamages",
                column: "RenterId");

            migrationBuilder.CreateIndex(
                name: "IX_RentalDamages_VehicleId",
                schema: "tms",
                table: "RentalDamages",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_RentalPayments_IdempotencyKey",
                schema: "tms",
                table: "RentalPayments",
                column: "IdempotencyKey",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RentalPayments_RentalAgreementId",
                schema: "tms",
                table: "RentalPayments",
                column: "RentalAgreementId");

            migrationBuilder.CreateIndex(
                name: "IX_RentalPayments_RentalDamageId",
                schema: "tms",
                table: "RentalPayments",
                column: "RentalDamageId");

            migrationBuilder.CreateIndex(
                name: "IX_RentalPayments_RenterId",
                schema: "tms",
                table: "RentalPayments",
                column: "RenterId");

            migrationBuilder.CreateIndex(
                name: "IX_RentalPlans_OrgUnitId_Code",
                schema: "tms",
                table: "RentalPlans",
                columns: new[] { "OrgUnitId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RentalPlans_RentalVehicleModelId",
                schema: "tms",
                table: "RentalPlans",
                column: "RentalVehicleModelId");

            migrationBuilder.CreateIndex(
                name: "IX_RentalPlans_VehicleModelId",
                schema: "tms",
                table: "RentalPlans",
                column: "VehicleModelId");

            migrationBuilder.CreateIndex(
                name: "IX_RentalRecharges_AgreementId",
                schema: "tms",
                table: "RentalRecharges",
                column: "AgreementId");

            migrationBuilder.CreateIndex(
                name: "IX_RentalRecharges_RenterId",
                schema: "tms",
                table: "RentalRecharges",
                column: "RenterId");

            migrationBuilder.CreateIndex(
                name: "IX_RentalVehicleModels_VehicleModelId",
                schema: "tms",
                table: "RentalVehicleModels",
                column: "VehicleModelId");

            migrationBuilder.CreateIndex(
                name: "IX_RentalVehicles_ActiveAgreementId",
                schema: "tms",
                table: "RentalVehicles",
                column: "ActiveAgreementId");

            migrationBuilder.CreateIndex(
                name: "IX_RentalVehicles_AssignedRenterId",
                schema: "tms",
                table: "RentalVehicles",
                column: "AssignedRenterId");

            migrationBuilder.CreateIndex(
                name: "IX_RentalVehicles_RentalVehicleModelId",
                schema: "tms",
                table: "RentalVehicles",
                column: "RentalVehicleModelId");

            migrationBuilder.CreateIndex(
                name: "IX_RentalVehicles_ServiceLocationId",
                schema: "tms",
                table: "RentalVehicles",
                column: "ServiceLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_RentalVehicles_VehicleId",
                schema: "tms",
                table: "RentalVehicles",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_RenterActivities_RenterId",
                schema: "tms",
                table: "RenterActivities",
                column: "RenterId");

            migrationBuilder.CreateIndex(
                name: "IX_RenterIdentityVerifications_RenterId",
                schema: "tms",
                table: "RenterIdentityVerifications",
                column: "RenterId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RenterReferrals_RefereeRenterId",
                schema: "tms",
                table: "RenterReferrals",
                column: "RefereeRenterId");

            migrationBuilder.CreateIndex(
                name: "IX_RenterReferrals_ReferrerRenterId",
                schema: "tms",
                table: "RenterReferrals",
                column: "ReferrerRenterId");

            migrationBuilder.CreateIndex(
                name: "IX_RideBookings_BookingTypeId",
                schema: "tms",
                table: "RideBookings",
                column: "BookingTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_RideBookings_CustomerId",
                schema: "tms",
                table: "RideBookings",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_RideBookings_ParentId",
                schema: "tms",
                table: "RideBookings",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_RideBookings_RiderId",
                schema: "tms",
                table: "RideBookings",
                column: "RiderId");

            migrationBuilder.CreateIndex(
                name: "IX_RideBookings_TripSheetId",
                schema: "tms",
                table: "RideBookings",
                column: "TripSheetId");

            migrationBuilder.CreateIndex(
                name: "IX_RideBookingTypes_OrgUnitId_Code",
                schema: "tms",
                table: "RideBookingTypes",
                columns: new[] { "OrgUnitId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RideServiceProviders_OrgUnitId_Code",
                schema: "tms",
                table: "RideServiceProviders",
                columns: new[] { "OrgUnitId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ServiceLocations_OrgBranchId",
                schema: "tms",
                table: "ServiceLocations",
                column: "OrgBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceLocations_OrgUnitId_Code_OrgBranchId",
                schema: "tms",
                table: "ServiceLocations",
                columns: new[] { "OrgUnitId", "Code", "OrgBranchId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StaffAccounts_OrgUnitId_OrgBranchId_ExternalSubject",
                schema: "tms",
                table: "StaffAccounts",
                columns: new[] { "OrgUnitId", "OrgBranchId", "ExternalSubject" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TransportShifts_OrgUnitId_Code",
                schema: "tms",
                table: "TransportShifts",
                columns: new[] { "OrgUnitId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TripSheetLineHeads_MetricUnitTypeId",
                schema: "tms",
                table: "TripSheetLineHeads",
                column: "MetricUnitTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_TripSheetLineHeads_OrgUnitId_Code",
                schema: "tms",
                table: "TripSheetLineHeads",
                columns: new[] { "OrgUnitId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TripSheetLineHeads_TripSheetLineTypeId",
                schema: "tms",
                table: "TripSheetLineHeads",
                column: "TripSheetLineTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_TripSheetLines_TripSheetId",
                schema: "tms",
                table: "TripSheetLines",
                column: "TripSheetId");

            migrationBuilder.CreateIndex(
                name: "IX_TripSheetLines_TripSheetLineHeadId",
                schema: "tms",
                table: "TripSheetLines",
                column: "TripSheetLineHeadId");

            migrationBuilder.CreateIndex(
                name: "IX_TripSheetLineTypes_OrgUnitId_Code",
                schema: "tms",
                table: "TripSheetLineTypes",
                columns: new[] { "OrgUnitId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TripSheets_DriverId",
                schema: "tms",
                table: "TripSheets",
                column: "DriverId");

            migrationBuilder.CreateIndex(
                name: "IX_TripSheets_OperatorId",
                schema: "tms",
                table: "TripSheets",
                column: "OperatorId");

            migrationBuilder.CreateIndex(
                name: "IX_TripSheets_VehicleId",
                schema: "tms",
                table: "TripSheets",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleAssignments_DriverId",
                schema: "tms",
                table: "VehicleAssignments",
                column: "DriverId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleAssignments_TransportShiftId",
                schema: "tms",
                table: "VehicleAssignments",
                column: "TransportShiftId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleAssignments_VehicleId",
                schema: "tms",
                table: "VehicleAssignments",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleCertificateTypes_OrgUnitId_Code_CountryId",
                schema: "tms",
                table: "VehicleCertificateTypes",
                columns: new[] { "OrgUnitId", "Code", "CountryId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VehicleCertifications_CertificateTypeId",
                schema: "tms",
                table: "VehicleCertifications",
                column: "CertificateTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleCertifications_VehicleId",
                schema: "tms",
                table: "VehicleCertifications",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleExchanges_AgreementId",
                schema: "tms",
                table: "VehicleExchanges",
                column: "AgreementId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleExchanges_FromVehicleId",
                schema: "tms",
                table: "VehicleExchanges",
                column: "FromVehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleExchanges_OrgUnitId_OrgBranchId_AgreementId",
                schema: "tms",
                table: "VehicleExchanges",
                columns: new[] { "OrgUnitId", "OrgBranchId", "AgreementId" });

            migrationBuilder.CreateIndex(
                name: "IX_VehicleExchanges_RenterId",
                schema: "tms",
                table: "VehicleExchanges",
                column: "RenterId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleExchanges_ToVehicleId",
                schema: "tms",
                table: "VehicleExchanges",
                column: "ToVehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleInspectionDetails_InspectionHeadId",
                schema: "tms",
                table: "VehicleInspectionDetails",
                column: "InspectionHeadId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleInspectionDetails_InspectionId",
                schema: "tms",
                table: "VehicleInspectionDetails",
                column: "InspectionId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleInspectionDetails_InspectionScheduleId",
                schema: "tms",
                table: "VehicleInspectionDetails",
                column: "InspectionScheduleId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleInspectionHeads_CertificateTypeId",
                schema: "tms",
                table: "VehicleInspectionHeads",
                column: "CertificateTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleInspectionHeads_OrgUnitId_Code",
                schema: "tms",
                table: "VehicleInspectionHeads",
                columns: new[] { "OrgUnitId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VehicleInspections_VehicleId",
                schema: "tms",
                table: "VehicleInspections",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleInspectionSchedules_InspectionHeadId",
                schema: "tms",
                table: "VehicleInspectionSchedules",
                column: "InspectionHeadId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleInspectionSchedules_VehicleId",
                schema: "tms",
                table: "VehicleInspectionSchedules",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleManufacturers_OrgUnitId_Code",
                schema: "tms",
                table: "VehicleManufacturers",
                columns: new[] { "OrgUnitId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VehicleModels_FuelTypeId",
                schema: "tms",
                table: "VehicleModels",
                column: "FuelTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleModels_ManufactureId",
                schema: "tms",
                table: "VehicleModels",
                column: "ManufactureId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleModels_OrgUnitId_Code",
                schema: "tms",
                table: "VehicleModels",
                columns: new[] { "OrgUnitId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VehicleModels_VehicleTypeId",
                schema: "tms",
                table: "VehicleModels",
                column: "VehicleTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleOperators_OpearatorId",
                schema: "tms",
                table: "VehicleOperators",
                column: "OpearatorId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleOperators_VehicleId",
                schema: "tms",
                table: "VehicleOperators",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_VehiclePayoutDetails_PayoutHeadId",
                schema: "tms",
                table: "VehiclePayoutDetails",
                column: "PayoutHeadId");

            migrationBuilder.CreateIndex(
                name: "IX_VehiclePayoutDetails_PayoutId",
                schema: "tms",
                table: "VehiclePayoutDetails",
                column: "PayoutId");

            migrationBuilder.CreateIndex(
                name: "IX_VehiclePayoutHeads_OrgUnitId_Code",
                schema: "tms",
                table: "VehiclePayoutHeads",
                columns: new[] { "OrgUnitId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VehiclePayoutPlanHeads_HeadId",
                schema: "tms",
                table: "VehiclePayoutPlanHeads",
                column: "HeadId");

            migrationBuilder.CreateIndex(
                name: "IX_VehiclePayoutPlanHeads_PlanId",
                schema: "tms",
                table: "VehiclePayoutPlanHeads",
                column: "PlanId");

            migrationBuilder.CreateIndex(
                name: "IX_VehiclePayoutPlans_OrgUnitId_Code",
                schema: "tms",
                table: "VehiclePayoutPlans",
                columns: new[] { "OrgUnitId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VehiclePayouts_VehicleId",
                schema: "tms",
                table: "VehiclePayouts",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_ContractorId",
                schema: "tms",
                table: "Vehicles",
                column: "ContractorId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_ContractTypeId",
                schema: "tms",
                table: "Vehicles",
                column: "ContractTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_FuelTypeId",
                schema: "tms",
                table: "Vehicles",
                column: "FuelTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_InsuranceCompanyId",
                schema: "tms",
                table: "Vehicles",
                column: "InsuranceCompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_InsuranceTypeId",
                schema: "tms",
                table: "Vehicles",
                column: "InsuranceTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_ModelId",
                schema: "tms",
                table: "Vehicles",
                column: "ModelId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_PlanId",
                schema: "tms",
                table: "Vehicles",
                column: "PlanId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_TripSheetLineTypeId",
                schema: "tms",
                table: "Vehicles",
                column: "TripSheetLineTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleTypes_OrgUnitId_Code",
                schema: "tms",
                table: "VehicleTypes",
                columns: new[] { "OrgUnitId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VerificationDocuments_CustomerId",
                schema: "tms",
                table: "VerificationDocuments",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationDocuments_DocumentTypeId",
                schema: "tms",
                table: "VerificationDocuments",
                column: "DocumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationDocuments_IdentityVerificationId",
                schema: "tms",
                table: "VerificationDocuments",
                column: "IdentityVerificationId");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationDocuments_RenterId",
                schema: "tms",
                table: "VerificationDocuments",
                column: "RenterId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_RentalAgreements_RentalAgreementId",
                schema: "tms",
                table: "Bookings",
                column: "RentalAgreementId",
                principalSchema: "tms",
                principalTable: "RentalAgreements",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_RentalVehicles_VehicleId",
                schema: "tms",
                table: "Bookings",
                column: "VehicleId",
                principalSchema: "tms",
                principalTable: "RentalVehicles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_IoTEvents_RentalVehicles_VehicleId",
                schema: "tms",
                table: "IoTEvents",
                column: "VehicleId",
                principalSchema: "tms",
                principalTable: "RentalVehicles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RentalAgreements_RentalVehicles_AllottedVehicleId",
                schema: "tms",
                table: "RentalAgreements",
                column: "AllottedVehicleId",
                principalSchema: "tms",
                principalTable: "RentalVehicles",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RentalVehicles_RentalAgreements_ActiveAgreementId",
                schema: "tms",
                table: "RentalVehicles");

            migrationBuilder.DropTable(
                name: "AuditLogs",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "AutomationJobs",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "Bookings",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "CustomerActivities",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "DistributedLocks",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "DriverPayoutDetails",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "DriverPayoutPlanHeads",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "InboxMessages",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "InspectionHeadFuelTypes",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "IoTEvents",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "MessageRoutes",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "Notifications",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "OrgMembers",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "OrgUnits",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "OrgUsers",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "OutboxMessages",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "RentalPayments",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "RentalRecharges",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "RenterActivities",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "RenterReferrals",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "StaffAccounts",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "TripSheetLines",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "VehicleAssignments",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "VehicleCertifications",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "VehicleExchanges",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "VehicleInspectionDetails",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "VehicleOperators",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "VehiclePayoutDetails",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "VehiclePayoutPlanHeads",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "VerificationDocuments",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "RideBookings",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "DriverPayouts",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "DriverPayoutHeads",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "RentalDamages",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "TripSheetLineHeads",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "VehicleInspectionSchedules",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "VehicleInspections",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "VehiclePayouts",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "VehiclePayoutHeads",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "DocumentTypes",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "RenterIdentityVerifications",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "Customers",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "RideBookingTypes",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "TripSheets",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "MetricUnitTypes",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "VehicleInspectionHeads",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "Drivers",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "RideServiceProviders",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "VehicleCertificateTypes",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "DriverPayoutPlans",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "LicenseTypes",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "TransportShifts",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "RentalAgreements",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "RentalPlans",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "RentalVehicles",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "RentalVehicleModels",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "Riders",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "ServiceLocations",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "Vehicles",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "OrgBranches",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "ContractTypes",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "InsuranceCompanies",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "InsuranceTypes",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "TripSheetLineTypes",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "VehicleContractors",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "VehicleModels",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "VehiclePayoutPlans",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "FuelTypes",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "VehicleManufacturers",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "VehicleTypes",
                schema: "tms");
        }
    }
}
