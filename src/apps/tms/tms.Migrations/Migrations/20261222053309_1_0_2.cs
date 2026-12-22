using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace tms.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class _1_0_2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RentalAgreements_Riders_RenterId",
                schema: "tms",
                table: "RentalAgreements");

            migrationBuilder.DropForeignKey(
                name: "FK_RentalDamages_Riders_RenterId",
                schema: "tms",
                table: "RentalDamages");

            migrationBuilder.DropForeignKey(
                name: "FK_RentalPayments_Riders_RenterId",
                schema: "tms",
                table: "RentalPayments");

            migrationBuilder.DropForeignKey(
                name: "FK_RentalRecharges_Riders_RenterId",
                schema: "tms",
                table: "RentalRecharges");

            migrationBuilder.DropForeignKey(
                name: "FK_RentalVehicles_Riders_AssignedRenterId",
                schema: "tms",
                table: "RentalVehicles");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleExchanges_Riders_RenterId",
                schema: "tms",
                table: "VehicleExchanges");

            migrationBuilder.DropIndex(
                name: "IX_VehicleExchanges_RenterId",
                schema: "tms",
                table: "VehicleExchanges");

            migrationBuilder.DropIndex(
                name: "IX_RentalVehicles_AssignedRenterId",
                schema: "tms",
                table: "RentalVehicles");

            migrationBuilder.DropIndex(
                name: "IX_RentalRecharges_RenterId",
                schema: "tms",
                table: "RentalRecharges");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_VehicleExchanges_RenterId",
                schema: "tms",
                table: "VehicleExchanges",
                column: "RenterId");

            migrationBuilder.CreateIndex(
                name: "IX_RentalVehicles_AssignedRenterId",
                schema: "tms",
                table: "RentalVehicles",
                column: "AssignedRenterId");

            migrationBuilder.CreateIndex(
                name: "IX_RentalRecharges_RenterId",
                schema: "tms",
                table: "RentalRecharges",
                column: "RenterId");

            migrationBuilder.AddForeignKey(
                name: "FK_RentalAgreements_Riders_RenterId",
                schema: "tms",
                table: "RentalAgreements",
                column: "RenterId",
                principalSchema: "tms",
                principalTable: "Riders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RentalDamages_Riders_RenterId",
                schema: "tms",
                table: "RentalDamages",
                column: "RenterId",
                principalSchema: "tms",
                principalTable: "Riders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RentalPayments_Riders_RenterId",
                schema: "tms",
                table: "RentalPayments",
                column: "RenterId",
                principalSchema: "tms",
                principalTable: "Riders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RentalRecharges_Riders_RenterId",
                schema: "tms",
                table: "RentalRecharges",
                column: "RenterId",
                principalSchema: "tms",
                principalTable: "Riders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RentalVehicles_Riders_AssignedRenterId",
                schema: "tms",
                table: "RentalVehicles",
                column: "AssignedRenterId",
                principalSchema: "tms",
                principalTable: "Riders",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleExchanges_Riders_RenterId",
                schema: "tms",
                table: "VehicleExchanges",
                column: "RenterId",
                principalSchema: "tms",
                principalTable: "Riders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
