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
            migrationBuilder.AddColumn<string>(
                name: "Code",
                schema: "edu",
                table: "UserReservationCategoryTypes",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                schema: "edu",
                table: "StudyStreamTypes",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                schema: "edu",
                table: "StudyProgramTypes",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                schema: "edu",
                table: "StudyModeTypes",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                schema: "edu",
                table: "StudyLevelTypes",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                schema: "edu",
                table: "StudyDegreeTypes",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                schema: "edu",
                table: "StudyBoardTypes",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                schema: "edu",
                table: "OrgSessions",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                schema: "edu",
                table: "OrgClassSections",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                schema: "edu",
                table: "OrgClasses",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                schema: "edu",
                table: "OrgBatches",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                schema: "edu",
                table: "FeeTypes",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                schema: "edu",
                table: "FeePlans",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                schema: "edu",
                table: "FeePenalityTypes",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                schema: "edu",
                table: "FeeConcessionTypes",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Code",
                schema: "edu",
                table: "UserReservationCategoryTypes");

            migrationBuilder.DropColumn(
                name: "Code",
                schema: "edu",
                table: "StudyStreamTypes");

            migrationBuilder.DropColumn(
                name: "Code",
                schema: "edu",
                table: "StudyProgramTypes");

            migrationBuilder.DropColumn(
                name: "Code",
                schema: "edu",
                table: "StudyModeTypes");

            migrationBuilder.DropColumn(
                name: "Code",
                schema: "edu",
                table: "StudyLevelTypes");

            migrationBuilder.DropColumn(
                name: "Code",
                schema: "edu",
                table: "StudyDegreeTypes");

            migrationBuilder.DropColumn(
                name: "Code",
                schema: "edu",
                table: "StudyBoardTypes");

            migrationBuilder.DropColumn(
                name: "Code",
                schema: "edu",
                table: "OrgSessions");

            migrationBuilder.DropColumn(
                name: "Code",
                schema: "edu",
                table: "OrgClassSections");

            migrationBuilder.DropColumn(
                name: "Code",
                schema: "edu",
                table: "OrgClasses");

            migrationBuilder.DropColumn(
                name: "Code",
                schema: "edu",
                table: "OrgBatches");

            migrationBuilder.DropColumn(
                name: "Code",
                schema: "edu",
                table: "FeeTypes");

            migrationBuilder.DropColumn(
                name: "Code",
                schema: "edu",
                table: "FeePlans");

            migrationBuilder.DropColumn(
                name: "Code",
                schema: "edu",
                table: "FeePenalityTypes");

            migrationBuilder.DropColumn(
                name: "Code",
                schema: "edu",
                table: "FeeConcessionTypes");
        }
    }
}
