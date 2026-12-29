using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace edu.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class _1_0_5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrgMembers",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "OrgUnits",
                schema: "edu");

            migrationBuilder.DropTable(
                name: "OrgUsers",
                schema: "edu");

            migrationBuilder.RenameColumn(
                name: "OrgUnitId",
                schema: "edu",
                table: "OrgBranches",
                newName: "OrgUnitIdRef");

            migrationBuilder.RenameIndex(
                name: "IX_OrgBranches_OrgUnitId_OrgBranchIdRef",
                schema: "edu",
                table: "OrgBranches",
                newName: "IX_OrgBranches_OrgUnitIdRef_OrgBranchIdRef");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "OrgUnitIdRef",
                schema: "edu",
                table: "OrgBranches",
                newName: "OrgUnitId");

            migrationBuilder.RenameIndex(
                name: "IX_OrgBranches_OrgUnitIdRef_OrgBranchIdRef",
                schema: "edu",
                table: "OrgBranches",
                newName: "IX_OrgBranches_OrgUnitId_OrgBranchIdRef");

            migrationBuilder.CreateTable(
                name: "OrgMembers",
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    OrgBranchId = table.Column<Guid>(type: "uuid", nullable: false),
                    OrgUnitId = table.Column<Guid>(type: "uuid", nullable: false),
                    OrgUserId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrgMembers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OrgUnits",
                schema: "edu",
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
                schema: "edu",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    ExternalUserRef = table.Column<Guid>(type: "uuid", nullable: false),
                    MobileNo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrgUsers", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrgMembers_OrgUserId_OrgUnitId",
                schema: "edu",
                table: "OrgMembers",
                columns: new[] { "OrgUserId", "OrgUnitId" },
                unique: true,
                filter: "\"IsDeleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_OrgUnits_OrgIdRef",
                schema: "edu",
                table: "OrgUnits",
                column: "OrgIdRef",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrgUsers_ExternalUserRef",
                schema: "edu",
                table: "OrgUsers",
                column: "ExternalUserRef",
                unique: true);
        }
    }
}
