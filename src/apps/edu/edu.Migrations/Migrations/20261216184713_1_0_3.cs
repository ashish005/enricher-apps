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
            migrationBuilder.AddColumn<int>(
                name: "Provider",
                schema: "edu",
                table: "OutboxMessages",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Provider",
                schema: "edu",
                table: "OutboxMessages");
        }
    }
}
