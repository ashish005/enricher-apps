using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace tms.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class _1_0_6 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AuditLogs",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EntityType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    EntityId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Action = table.Column<int>(type: "integer", nullable: false),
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
                    Status = table.Column<int>(type: "integer", nullable: false),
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
                name: "Bookings",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BookingRef = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    IdempotencyKey = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    RiderId = table.Column<Guid>(type: "uuid", nullable: false),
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
                        name: "FK_Bookings_RentalAgreements_RentalAgreementId",
                        column: x => x.RentalAgreementId,
                        principalSchema: "tms",
                        principalTable: "RentalAgreements",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Bookings_RentalVehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalSchema: "tms",
                        principalTable: "RentalVehicles",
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
                    table.ForeignKey(
                        name: "FK_IoTEvents_RentalVehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalSchema: "tms",
                        principalTable: "RentalVehicles",
                        principalColumn: "Id");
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
                name: "IX_StaffAccounts_OrgUnitId_OrgBranchId_ExternalSubject",
                schema: "tms",
                table: "StaffAccounts",
                columns: new[] { "OrgUnitId", "OrgBranchId", "ExternalSubject" },
                unique: true);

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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
                name: "DistributedLocks",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "IoTEvents",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "StaffAccounts",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "VehicleExchanges",
                schema: "tms");
        }
    }
}
