START TRANSACTION;
ALTER TABLE tms."VehicleTypes" ADD "Code" character varying(50);

ALTER TABLE tms."VehiclePayouts" ADD "IdempotencyKey" character varying(120) NOT NULL DEFAULT '';

ALTER TABLE tms."VehiclePayouts" ADD "PayoutStatus" character varying(30) NOT NULL DEFAULT '';

ALTER TABLE tms."VehiclePayoutPlans" ADD "Code" character varying(50);

ALTER TABLE tms."VehiclePayoutHeads" ADD "Code" character varying(50);

ALTER TABLE tms."VehicleModels" ADD "Code" character varying(50);

ALTER TABLE tms."VehicleManufacturers" ADD "Code" character varying(50);

ALTER TABLE tms."VehicleInspectionHeads" ADD "Code" character varying(50) NOT NULL DEFAULT '';

ALTER TABLE tms."VehicleCertificateTypes" ADD "Code" character varying(50);

ALTER TABLE tms."TripSheetLineTypes" ADD "Code" character varying(50);

ALTER TABLE tms."TripSheetLineHeads" ADD "Code" character varying(50) NOT NULL DEFAULT '';

ALTER TABLE tms."TransportShifts" ADD "Code" character varying(50);

ALTER TABLE tms."ServiceLocations" ADD "Code" character varying(50);

ALTER TABLE tms."RideServiceProviders" ADD "Code" character varying(50);

ALTER TABLE tms."RideBookingTypes" ADD "Code" character varying(50);

ALTER TABLE tms."RentalPlans" ADD "Code" character varying(50);

ALTER TABLE tms."RentalAgreements" ALTER COLUMN "TerminationDetails" TYPE jsonb USING "TerminationDetails"::jsonb;

ALTER TABLE tms."RentalAgreements" ADD "DepositRefundStatus" character varying(20) NOT NULL DEFAULT '';

ALTER TABLE tms."RentalAgreements" ADD "EarlyTerminationFeePct" numeric;

ALTER TABLE tms."RentalAgreements" ADD "LateFeeAccrued" numeric NOT NULL DEFAULT 0.0;

ALTER TABLE tms."RentalAgreements" ADD "TerminatedAt" timestamp with time zone;

ALTER TABLE tms."RentalAgreements" ADD "TerminationFeeAmount" numeric;

ALTER TABLE tms."RentalAgreements" ADD "TerminationReason" character varying(500);

ALTER TABLE tms."OutboxMessages" ADD "ModifiedBy" uuid;

ALTER TABLE tms."OutboxMessages" ADD "ModifiedDate" timestamp with time zone;

ALTER TABLE tms."MetricUnitTypes" ADD "Code" character varying(50);

ALTER TABLE tms."LicenseTypes" ADD "Code" character varying(50);

ALTER TABLE tms."InsuranceTypes" ADD "Code" character varying(50);

ALTER TABLE tms."InsuranceCompanies" ADD "Code" character varying(50) NOT NULL DEFAULT '';

ALTER TABLE tms."FuelTypes" ADD "Code" character varying(50);

ALTER TABLE tms."DriverPayouts" ADD "IdempotencyKey" character varying(120) NOT NULL DEFAULT '';

ALTER TABLE tms."DriverPayouts" ADD "PayoutStatus" character varying(30) NOT NULL DEFAULT '';

ALTER TABLE tms."DriverPayoutPlans" ADD "Code" character varying(50);

ALTER TABLE tms."DriverPayoutHeads" ADD "Code" character varying(50);

ALTER TABLE tms."DocumentTypes" ALTER COLUMN "Code" DROP NOT NULL;

ALTER TABLE tms."ContractTypes" ADD "Code" character varying(50);

ALTER TABLE tms."AutomationJobs" ALTER COLUMN "Status" TYPE character varying(50);

ALTER TABLE tms."AuditLogs" ALTER COLUMN "Action" TYPE character varying(50);

CREATE UNIQUE INDEX "IX_VehicleTypes_OrgUnitId_Code" ON tms."VehicleTypes" ("OrgUnitId", "Code");

CREATE UNIQUE INDEX "IX_VehiclePayoutPlans_OrgUnitId_Code" ON tms."VehiclePayoutPlans" ("OrgUnitId", "Code");

CREATE UNIQUE INDEX "IX_VehiclePayoutHeads_OrgUnitId_Code" ON tms."VehiclePayoutHeads" ("OrgUnitId", "Code");

CREATE UNIQUE INDEX "IX_VehicleModels_OrgUnitId_Code" ON tms."VehicleModels" ("OrgUnitId", "Code");

CREATE UNIQUE INDEX "IX_VehicleManufacturers_OrgUnitId_Code" ON tms."VehicleManufacturers" ("OrgUnitId", "Code");

CREATE UNIQUE INDEX "IX_VehicleInspectionHeads_OrgUnitId_Code" ON tms."VehicleInspectionHeads" ("OrgUnitId", "Code");

CREATE UNIQUE INDEX "IX_VehicleCertificateTypes_OrgUnitId_Code_CountryId" ON tms."VehicleCertificateTypes" ("OrgUnitId", "Code", "CountryId");

CREATE UNIQUE INDEX "IX_TripSheetLineTypes_OrgUnitId_Code" ON tms."TripSheetLineTypes" ("OrgUnitId", "Code");

CREATE UNIQUE INDEX "IX_TripSheetLineHeads_OrgUnitId_Code" ON tms."TripSheetLineHeads" ("OrgUnitId", "Code");

CREATE UNIQUE INDEX "IX_TransportShifts_OrgUnitId_Code" ON tms."TransportShifts" ("OrgUnitId", "Code");

CREATE UNIQUE INDEX "IX_ServiceLocations_OrgUnitId_Code_OrgBranchId" ON tms."ServiceLocations" ("OrgUnitId", "Code", "OrgBranchId");

CREATE UNIQUE INDEX "IX_RideServiceProviders_OrgUnitId_Code" ON tms."RideServiceProviders" ("OrgUnitId", "Code");

CREATE UNIQUE INDEX "IX_RideBookingTypes_OrgUnitId_Code" ON tms."RideBookingTypes" ("OrgUnitId", "Code");

CREATE UNIQUE INDEX "IX_RentalPlans_OrgUnitId_Code" ON tms."RentalPlans" ("OrgUnitId", "Code");

CREATE UNIQUE INDEX "IX_MetricUnitTypes_OrgUnitId_Code" ON tms."MetricUnitTypes" ("OrgUnitId", "Code");

CREATE UNIQUE INDEX "IX_LicenseTypes_OrgUnitId_Code_CountryId" ON tms."LicenseTypes" ("OrgUnitId", "Code", "CountryId");

CREATE UNIQUE INDEX "IX_InsuranceTypes_OrgUnitId_Code" ON tms."InsuranceTypes" ("OrgUnitId", "Code");

CREATE UNIQUE INDEX "IX_InsuranceCompanies_OrgUnitId_Code_CountryId" ON tms."InsuranceCompanies" ("OrgUnitId", "Code", "CountryId");

CREATE UNIQUE INDEX "IX_FuelTypes_OrgUnitId_Code" ON tms."FuelTypes" ("OrgUnitId", "Code");

CREATE UNIQUE INDEX "IX_DriverPayoutPlans_OrgUnitId_Code" ON tms."DriverPayoutPlans" ("OrgUnitId", "Code");

CREATE UNIQUE INDEX "IX_DriverPayoutHeads_OrgUnitId_Code" ON tms."DriverPayoutHeads" ("OrgUnitId", "Code");

CREATE UNIQUE INDEX "IX_ContractTypes_OrgUnitId_Code" ON tms."ContractTypes" ("OrgUnitId", "Code");

INSERT INTO tms."__MigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261219001927_1_0_7', '10.0.16');

COMMIT;
