using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace edu.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class _1_0_3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CountryId",
                schema: "edu",
                table: "StudyStreamTypes");

            migrationBuilder.DropColumn(
                name: "CountryId",
                schema: "edu",
                table: "StudyProgramTypes");

            migrationBuilder.DropColumn(
                name: "CountryId",
                schema: "edu",
                table: "StudyLevelTypes");

            migrationBuilder.DropColumn(
                name: "CountryId",
                schema: "edu",
                table: "FeeTypes");

            migrationBuilder.DropColumn(
                name: "CountryId",
                schema: "edu",
                table: "Courses");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CountryId",
                schema: "edu",
                table: "StudyStreamTypes",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CountryId",
                schema: "edu",
                table: "StudyProgramTypes",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CountryId",
                schema: "edu",
                table: "StudyLevelTypes",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CountryId",
                schema: "edu",
                table: "FeeTypes",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CountryId",
                schema: "edu",
                table: "Courses",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }
    }
}
