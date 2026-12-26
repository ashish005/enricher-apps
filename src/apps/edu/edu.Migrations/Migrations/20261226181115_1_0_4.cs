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
                name: "CountryId",
                schema: "edu",
                table: "StudyDegreeTypes");

            migrationBuilder.DropColumn(
                name: "CountryId",
                schema: "edu",
                table: "StudyBoardTypes");

            migrationBuilder.DropColumn(
                name: "CountryId",
                schema: "edu",
                table: "OrgBranches");

            migrationBuilder.AddColumn<string>(
                name: "CountryCode",
                schema: "edu",
                table: "OrgBranches",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CountryCode",
                schema: "edu",
                table: "OrgBranches");

            migrationBuilder.AddColumn<int>(
                name: "CountryId",
                schema: "edu",
                table: "StudyDegreeTypes",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CountryId",
                schema: "edu",
                table: "StudyBoardTypes",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CountryId",
                schema: "edu",
                table: "OrgBranches",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }
    }
}
