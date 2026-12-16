START TRANSACTION;
DROP TABLE TMS."Countries";

DROP TABLE TMS."OrgWorkflowPhaseStepTasks";

DROP TABLE TMS."VehicleModelCountryAvailabilities";

DROP TABLE TMS."OrgWorkflowPhaseSteps";

DROP TABLE TMS."OrgWorkflowPhases";

DROP TABLE TMS."OrgWorkflows";

ALTER TABLE TMS."VehicleInspectionHeads" DROP COLUMN "CountryId";

ALTER TABLE TMS."RenterIdentityVerifications" DROP COLUMN "CountryCode";

ALTER TABLE TMS."OrgBranches" DROP COLUMN "ModifiedBy";

ALTER TABLE TMS."OrgBranches" DROP COLUMN "ModifiedDate";

ALTER TABLE TMS."DocumentTypes" DROP COLUMN "CountryCode";

ALTER TABLE TMS."OrgBranches" RENAME COLUMN "TimeZoneOverridden" TO "SeedApplied";

ALTER TABLE TMS."OrgBranches" ALTER COLUMN "TimeZoneId" TYPE character varying(100);

ALTER TABLE TMS."OrgBranches" ALTER COLUMN "Name" TYPE character varying(200);
ALTER TABLE TMS."OrgBranches" ALTER COLUMN "Name" DROP NOT NULL;

ALTER TABLE TMS."OrgBranches" ADD "OrgBranchIdRef" uuid NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';

CREATE TABLE TMS."OrgMembers" (
    "Id" uuid NOT NULL,
    "OrgUserId" uuid NOT NULL,
    "OrgUnitId" uuid NOT NULL,
    "OrgBranchId" uuid NOT NULL,
    "IsActive" boolean NOT NULL,
    "IsDeleted" boolean NOT NULL,
    "IsLocked" boolean NOT NULL,
    "CreatedDate" timestamp with time zone NOT NULL,
    "CreatedBy" uuid NOT NULL,
    CONSTRAINT "PK_OrgMembers" PRIMARY KEY ("Id")
);

CREATE TABLE TMS."OrgUnits" (
    "Id" uuid NOT NULL,
    "OrgIdRef" uuid NOT NULL,
    CONSTRAINT "PK_OrgUnits" PRIMARY KEY ("Id")
);

CREATE TABLE TMS."OrgUsers" (
    "Id" uuid NOT NULL,
    "ExternalUserRef" uuid NOT NULL,
    "Name" character varying(200),
    "Email" character varying(200),
    "MobileNo" character varying(30),
    CONSTRAINT "PK_OrgUsers" PRIMARY KEY ("Id")
);

CREATE UNIQUE INDEX "IX_OrgBranches_OrgUnitId_OrgBranchIdRef" ON TMS."OrgBranches" ("OrgUnitId", "OrgBranchIdRef") WHERE "IsDeleted" = false;

CREATE UNIQUE INDEX "IX_OrgMembers_OrgUserId_OrgUnitId" ON TMS."OrgMembers" ("OrgUserId", "OrgUnitId") WHERE "IsDeleted" = false;

CREATE UNIQUE INDEX "IX_OrgUnits_OrgIdRef" ON TMS."OrgUnits" ("OrgIdRef");

CREATE UNIQUE INDEX "IX_OrgUsers_ExternalUserRef" ON TMS."OrgUsers" ("ExternalUserRef");

INSERT INTO TMS."__MigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261215140719_1_0_2', '10.0.16');

COMMIT;

