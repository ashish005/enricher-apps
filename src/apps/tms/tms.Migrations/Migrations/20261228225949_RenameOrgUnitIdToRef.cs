using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace tms.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class RenameOrgUnitIdToRef : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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
                name: "IX_VehicleCertificateTypes_OrgUnitId_Code_CountryId",
                schema: "tms",
                table: "VehicleCertificateTypes");

            migrationBuilder.DropIndex(
                name: "IX_LicenseTypes_OrgUnitId_Code_CountryId",
                schema: "tms",
                table: "LicenseTypes");

            migrationBuilder.DropIndex(
                name: "IX_InsuranceCompanies_OrgUnitId_Code_CountryId",
                schema: "tms",
                table: "InsuranceCompanies");

            migrationBuilder.DropColumn(
                name: "CountryId",
                schema: "tms",
                table: "VehicleCertificateTypes");

            migrationBuilder.DropColumn(
                name: "CountryId",
                schema: "tms",
                table: "OrgBranches");

            migrationBuilder.DropColumn(
                name: "CountryId",
                schema: "tms",
                table: "LicenseTypes");

            migrationBuilder.DropColumn(
                name: "CountryId",
                schema: "tms",
                table: "InsuranceCompanies");

            migrationBuilder.RenameColumn(
                name: "OrgUnitId",
                schema: "tms",
                table: "OrgBranches",
                newName: "OrgUnitIdRef");

            migrationBuilder.RenameIndex(
                name: "IX_OrgBranches_OrgUnitId_OrgBranchIdRef",
                schema: "tms",
                table: "OrgBranches",
                newName: "IX_OrgBranches_OrgUnitIdRef_OrgBranchIdRef");

            migrationBuilder.AddColumn<string>(
                name: "CountryCode",
                schema: "tms",
                table: "OrgBranches",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_VehicleCertificateTypes_OrgUnitId_Code",
                schema: "tms",
                table: "VehicleCertificateTypes",
                columns: new[] { "OrgUnitId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LicenseTypes_OrgUnitId_Code",
                schema: "tms",
                table: "LicenseTypes",
                columns: new[] { "OrgUnitId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InsuranceCompanies_OrgUnitId_Code",
                schema: "tms",
                table: "InsuranceCompanies",
                columns: new[] { "OrgUnitId", "Code" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_VehicleCertificateTypes_OrgUnitId_Code",
                schema: "tms",
                table: "VehicleCertificateTypes");

            migrationBuilder.DropIndex(
                name: "IX_LicenseTypes_OrgUnitId_Code",
                schema: "tms",
                table: "LicenseTypes");

            migrationBuilder.DropIndex(
                name: "IX_InsuranceCompanies_OrgUnitId_Code",
                schema: "tms",
                table: "InsuranceCompanies");

            migrationBuilder.DropColumn(
                name: "CountryCode",
                schema: "tms",
                table: "OrgBranches");

            migrationBuilder.RenameColumn(
                name: "OrgUnitIdRef",
                schema: "tms",
                table: "OrgBranches",
                newName: "OrgUnitId");

            migrationBuilder.RenameIndex(
                name: "IX_OrgBranches_OrgUnitIdRef_OrgBranchIdRef",
                schema: "tms",
                table: "OrgBranches",
                newName: "IX_OrgBranches_OrgUnitId_OrgBranchIdRef");

            migrationBuilder.AddColumn<int>(
                name: "CountryId",
                schema: "tms",
                table: "VehicleCertificateTypes",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CountryId",
                schema: "tms",
                table: "OrgBranches",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CountryId",
                schema: "tms",
                table: "LicenseTypes",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CountryId",
                schema: "tms",
                table: "InsuranceCompanies",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "OrgMembers",
                schema: "tms",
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
                name: "IX_VehicleCertificateTypes_OrgUnitId_Code_CountryId",
                schema: "tms",
                table: "VehicleCertificateTypes",
                columns: new[] { "OrgUnitId", "Code", "CountryId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LicenseTypes_OrgUnitId_Code_CountryId",
                schema: "tms",
                table: "LicenseTypes",
                columns: new[] { "OrgUnitId", "Code", "CountryId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InsuranceCompanies_OrgUnitId_Code_CountryId",
                schema: "tms",
                table: "InsuranceCompanies",
                columns: new[] { "OrgUnitId", "Code", "CountryId" },
                unique: true);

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
    }
}
