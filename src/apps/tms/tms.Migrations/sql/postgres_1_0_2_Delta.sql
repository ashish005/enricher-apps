START TRANSACTION;
ALTER TABLE tms."RentalAgreements" DROP CONSTRAINT "FK_RentalAgreements_Riders_RenterId";

ALTER TABLE tms."RentalDamages" DROP CONSTRAINT "FK_RentalDamages_Riders_RenterId";

ALTER TABLE tms."RentalPayments" DROP CONSTRAINT "FK_RentalPayments_Riders_RenterId";

ALTER TABLE tms."RentalRecharges" DROP CONSTRAINT "FK_RentalRecharges_Riders_RenterId";

ALTER TABLE tms."RentalVehicles" DROP CONSTRAINT "FK_RentalVehicles_Riders_AssignedRenterId";

ALTER TABLE tms."VehicleExchanges" DROP CONSTRAINT "FK_VehicleExchanges_Riders_RenterId";

DROP INDEX tms."IX_VehicleExchanges_RenterId";

DROP INDEX tms."IX_RentalVehicles_AssignedRenterId";

DROP INDEX tms."IX_RentalRecharges_RenterId";

INSERT INTO tms."__MigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261222053309_1_0_2', '10.0.16');

COMMIT;

