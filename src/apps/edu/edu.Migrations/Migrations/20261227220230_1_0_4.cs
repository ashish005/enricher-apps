using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace edu.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class _1_0_4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VendorId",
                schema: "edu",
                table: "Transports");

            migrationBuilder.DropColumn(
                name: "NationalityId",
                schema: "edu",
                table: "Students");

            migrationBuilder.AddColumn<Guid>(
                name: "OrgBranchId",
                schema: "edu",
                table: "Transports",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<string>(
                name: "RegistrationNo",
                schema: "edu",
                table: "Students",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "ExternalSubject",
                schema: "edu",
                table: "Students",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ExternalAccountRef",
                schema: "edu",
                table: "Students",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "OrgBranchId",
                schema: "edu",
                table: "Students",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "OrgBranchId",
                schema: "edu",
                table: "StudentBatches",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "OrgBranchId",
                schema: "edu",
                table: "Periods",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                schema: "edu",
                table: "OrgSessions",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "OrgBranchId",
                schema: "edu",
                table: "OrgSessions",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "edu",
                table: "OrgClassSections",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                schema: "edu",
                table: "OrgClassSections",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "OrgBranchId",
                schema: "edu",
                table: "OrgClassSections",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "OrgBranchId",
                schema: "edu",
                table: "FeeStructureSchedules",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "OrgBranchId",
                schema: "edu",
                table: "FeeStructures",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<string>(
                name: "ChallanNo",
                schema: "edu",
                table: "FeeChallans",
                type: "character varying(60)",
                maxLength: 60,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<Guid>(
                name: "OrgBranchId",
                schema: "edu",
                table: "FeeChallans",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "OrgBranchId",
                schema: "edu",
                table: "FeeChallanReceipts",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "OrgBranchId",
                schema: "edu",
                table: "FeeChallanDetails",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OrgBranchId",
                schema: "edu",
                table: "Transports");

            migrationBuilder.DropColumn(
                name: "OrgBranchId",
                schema: "edu",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "OrgBranchId",
                schema: "edu",
                table: "StudentBatches");

            migrationBuilder.DropColumn(
                name: "OrgBranchId",
                schema: "edu",
                table: "Periods");

            migrationBuilder.DropColumn(
                name: "OrgBranchId",
                schema: "edu",
                table: "OrgSessions");

            migrationBuilder.DropColumn(
                name: "OrgBranchId",
                schema: "edu",
                table: "OrgClassSections");

            migrationBuilder.DropColumn(
                name: "OrgBranchId",
                schema: "edu",
                table: "FeeStructureSchedules");

            migrationBuilder.DropColumn(
                name: "OrgBranchId",
                schema: "edu",
                table: "FeeStructures");

            migrationBuilder.DropColumn(
                name: "OrgBranchId",
                schema: "edu",
                table: "FeeChallans");

            migrationBuilder.DropColumn(
                name: "OrgBranchId",
                schema: "edu",
                table: "FeeChallanReceipts");

            migrationBuilder.DropColumn(
                name: "OrgBranchId",
                schema: "edu",
                table: "FeeChallanDetails");

            migrationBuilder.AddColumn<int>(
                name: "VendorId",
                schema: "edu",
                table: "Transports",
                type: "integer",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RegistrationNo",
                schema: "edu",
                table: "Students",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ExternalSubject",
                schema: "edu",
                table: "Students",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ExternalAccountRef",
                schema: "edu",
                table: "Students",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NationalityId",
                schema: "edu",
                table: "Students",
                type: "integer",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                schema: "edu",
                table: "OrgSessions",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "edu",
                table: "OrgClassSections",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                schema: "edu",
                table: "OrgClassSections",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ChallanNo",
                schema: "edu",
                table: "FeeChallans",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(60)",
                oldMaxLength: 60);
        }
    }
}
