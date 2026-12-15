START TRANSACTION;
DROP TABLE tms."Countries";

DROP TABLE tms."OrgWorkflowPhaseStepTasks";

DROP TABLE tms."VehicleModelCountryAvailabilities";

DROP TABLE tms."OrgWorkflowPhaseSteps";

DROP TABLE tms."OrgWorkflowPhases";

DROP TABLE tms."OrgWorkflows";

ALTER TABLE tms."VehicleInspectionHeads" DROP COLUMN "CountryId";

ALTER TABLE tms."RenterIdentityVerifications" DROP COLUMN "CountryCode";

ALTER TABLE tms."OrgBranches" DROP COLUMN "ModifiedBy";

ALTER TABLE tms."OrgBranches" DROP COLUMN "ModifiedDate";

ALTER TABLE tms."DocumentTypes" DROP COLUMN "CountryCode";

ALTER TABLE tms."OrgBranches" RENAME COLUMN "TimeZoneOverridden" TO "SeedApplied";

ALTER TABLE tms."OrgBranches" ALTER COLUMN "TimeZoneId" TYPE character varying(100);

ALTER TABLE tms."OrgBranches" ALTER COLUMN "Name" TYPE character varying(200);
ALTER TABLE tms."OrgBranches" ALTER COLUMN "Name" DROP NOT NULL;

ALTER TABLE tms."OrgBranches" ADD "OrgBranchIdRef" uuid NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';

CREATE TABLE tms."OrgMembers" (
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

CREATE TABLE tms."OrgUnits" (
    "Id" uuid NOT NULL,
    "OrgIdRef" uuid NOT NULL,
    CONSTRAINT "PK_OrgUnits" PRIMARY KEY ("Id")
);

CREATE TABLE tms."OrgUsers" (
    "Id" uuid NOT NULL,
    "ExternalUserRef" uuid NOT NULL,
    "Name" character varying(200),
    "Email" character varying(200),
    "MobileNo" character varying(30),
    CONSTRAINT "PK_OrgUsers" PRIMARY KEY ("Id")
);

CREATE UNIQUE INDEX "IX_OrgBranches_OrgUnitId_OrgBranchIdRef" ON tms."OrgBranches" ("OrgUnitId", "OrgBranchIdRef") WHERE "IsDeleted" = false;

CREATE UNIQUE INDEX "IX_OrgMembers_OrgUserId_OrgUnitId" ON tms."OrgMembers" ("OrgUserId", "OrgUnitId") WHERE "IsDeleted" = false;

CREATE UNIQUE INDEX "IX_OrgUnits_OrgIdRef" ON tms."OrgUnits" ("OrgIdRef");

CREATE UNIQUE INDEX "IX_OrgUsers_ExternalUserRef" ON tms."OrgUsers" ("ExternalUserRef");

INSERT INTO tms."__MigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261215140719_1_0_2', '10.0.16');

COMMIT;

