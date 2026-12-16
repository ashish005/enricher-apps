using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace TMS.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class _1_0_2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Countries",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "OrgWorkflowPhaseStepTasks",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "VehicleModelCountryAvailabilities",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "OrgWorkflowPhaseSteps",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "OrgWorkflowPhases",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "OrgWorkflows",
                schema: "tms");

            migrationBuilder.DropColumn(
                name: "CountryId",
                schema: "tms",
                table: "VehicleInspectionHeads");

            migrationBuilder.DropColumn(
                name: "CountryCode",
                schema: "tms",
                table: "RenterIdentityVerifications");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                schema: "tms",
                table: "OrgBranches");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                schema: "tms",
                table: "OrgBranches");

            migrationBuilder.DropColumn(
                name: "CountryCode",
                schema: "tms",
                table: "DocumentTypes");

            migrationBuilder.RenameColumn(
                name: "TimeZoneOverridden",
                schema: "tms",
                table: "OrgBranches",
                newName: "SeedApplied");

            migrationBuilder.AlterColumn<string>(
                name: "TimeZoneId",
                schema: "tms",
                table: "OrgBranches",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "tms",
                table: "OrgBranches",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<Guid>(
                name: "OrgBranchIdRef",
                schema: "tms",
                table: "OrgBranches",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrgMembers",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "OrgUnits",
                schema: "tms");

            migrationBuilder.DropTable(
                name: "OrgUsers",
                schema: "tms");

            migrationBuilder.DropIndex(
                name: "IX_OrgBranches_OrgUnitId_OrgBranchIdRef",
                schema: "tms",
                table: "OrgBranches");

            migrationBuilder.DropColumn(
                name: "OrgBranchIdRef",
                schema: "tms",
                table: "OrgBranches");

            migrationBuilder.RenameColumn(
                name: "SeedApplied",
                schema: "tms",
                table: "OrgBranches",
                newName: "TimeZoneOverridden");

            migrationBuilder.AddColumn<int>(
                name: "CountryId",
                schema: "tms",
                table: "VehicleInspectionHeads",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CountryCode",
                schema: "tms",
                table: "RenterIdentityVerifications",
                type: "character varying(2)",
                maxLength: 2,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TimeZoneId",
                schema: "tms",
                table: "OrgBranches",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "tms",
                table: "OrgBranches",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ModifiedBy",
                schema: "tms",
                table: "OrgBranches",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ModifiedDate",
                schema: "tms",
                table: "OrgBranches",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CountryCode",
                schema: "tms",
                table: "DocumentTypes",
                type: "character varying(2)",
                maxLength: 2,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Countries",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CurrencyCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    DefaultTimeZoneId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    MetricUnit = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Countries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OrgWorkflows",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ParentId = table.Column<int>(type: "integer", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    MasterType = table.Column<string>(type: "text", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Name = table.Column<string>(type: "text", nullable: false),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrgWorkflows", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrgWorkflows_OrgWorkflows_ParentId",
                        column: x => x.ParentId,
                        principalSchema: "tms",
                        principalTable: "OrgWorkflows",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "VehicleModelCountryAvailabilities",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    VehicleModelId = table.Column<int>(type: "integer", nullable: false),
                    CountryId = table.Column<int>(type: "integer", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsAvailable = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleModelCountryAvailabilities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VehicleModelCountryAvailabilities_VehicleModels_VehicleMode~",
                        column: x => x.VehicleModelId,
                        principalSchema: "tms",
                        principalTable: "VehicleModels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrgWorkflowPhases",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OrgWorkflowId = table.Column<int>(type: "integer", nullable: false),
                    Color = table.Column<string>(type: "text", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDefault = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Name = table.Column<string>(type: "text", nullable: false),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrgWorkflowPhases", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrgWorkflowPhases_OrgWorkflows_OrgWorkflowId",
                        column: x => x.OrgWorkflowId,
                        principalSchema: "tms",
                        principalTable: "OrgWorkflows",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrgWorkflowPhaseSteps",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OrgWorkflowPhaseId = table.Column<int>(type: "integer", nullable: false),
                    AssignedToRole = table.Column<string>(type: "text", nullable: false),
                    CanAutoGenerateTask = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Name = table.Column<string>(type: "text", nullable: false),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrgWorkflowPhaseSteps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrgWorkflowPhaseSteps_OrgWorkflowPhases_OrgWorkflowPhaseId",
                        column: x => x.OrgWorkflowPhaseId,
                        principalSchema: "tms",
                        principalTable: "OrgWorkflowPhases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrgWorkflowPhaseStepTasks",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OrgWorkflowPhaseStepId = table.Column<int>(type: "integer", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    MasterType = table.Column<string>(type: "text", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Name = table.Column<string>(type: "text", nullable: false),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrgWorkflowPhaseStepTasks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrgWorkflowPhaseStepTasks_OrgWorkflowPhaseSteps_OrgWorkflow~",
                        column: x => x.OrgWorkflowPhaseStepId,
                        principalSchema: "tms",
                        principalTable: "OrgWorkflowPhaseSteps",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrgWorkflowPhases_OrgWorkflowId",
                schema: "tms",
                table: "OrgWorkflowPhases",
                column: "OrgWorkflowId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgWorkflowPhaseSteps_OrgWorkflowPhaseId",
                schema: "tms",
                table: "OrgWorkflowPhaseSteps",
                column: "OrgWorkflowPhaseId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgWorkflowPhaseStepTasks_OrgWorkflowPhaseStepId",
                schema: "tms",
                table: "OrgWorkflowPhaseStepTasks",
                column: "OrgWorkflowPhaseStepId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgWorkflows_ParentId",
                schema: "tms",
                table: "OrgWorkflows",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleModelCountryAvailabilities_VehicleModelId_CountryId",
                schema: "tms",
                table: "VehicleModelCountryAvailabilities",
                columns: new[] { "VehicleModelId", "CountryId" },
                unique: true);
        }
    }
}
