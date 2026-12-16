using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace tms.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class _1_0_3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SeedStatus",
                schema: "tms",
                table: "OrgBranches");

            migrationBuilder.AddColumn<bool>(
                name: "ApplyDemoSeed",
                schema: "tms",
                table: "OrgBranches",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "SeedNextAttemptAt",
                schema: "tms",
                table: "OrgBranches",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "SeedRequestedAt",
                schema: "tms",
                table: "OrgBranches",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SeedStatusEnum",
                schema: "tms",
                table: "OrgBranches",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                schema: "tms",
                table: "OrgBranches",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "OutboxMessages",
                schema: "tms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MessageType = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Destination = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Payload = table.Column<string>(type: "jsonb", nullable: false),
                    Priority = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    RetryCount = table.Column<int>(type: "integer", nullable: false),
                    ProcessedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ErrorMessage = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    NextRetryAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OutboxMessages", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OutboxMessages_FetchPending",
                schema: "tms",
                table: "OutboxMessages",
                columns: new[] { "Destination", "Status", "NextRetryAt", "Priority", "CreatedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OutboxMessages",
                schema: "tms");

            migrationBuilder.DropColumn(
                name: "ApplyDemoSeed",
                schema: "tms",
                table: "OrgBranches");

            migrationBuilder.DropColumn(
                name: "SeedNextAttemptAt",
                schema: "tms",
                table: "OrgBranches");

            migrationBuilder.DropColumn(
                name: "SeedRequestedAt",
                schema: "tms",
                table: "OrgBranches");

            migrationBuilder.DropColumn(
                name: "SeedStatusEnum",
                schema: "tms",
                table: "OrgBranches");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "tms",
                table: "OrgBranches");

            migrationBuilder.AddColumn<string>(
                name: "SeedStatus",
                schema: "tms",
                table: "OrgBranches",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);
        }
    }
}
