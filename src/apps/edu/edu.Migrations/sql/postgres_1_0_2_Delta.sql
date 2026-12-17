START TRANSACTION;
DROP TABLE edu."BloodGroups";

DROP TABLE edu."Employees";

DROP TABLE edu."FrequencyTypes";

DROP TABLE edu."OrgTasks";

DROP TABLE edu."ProfileDocuments";

DROP TABLE edu."UserGenderTypes";

DROP TABLE edu."UserMaritalStatusTypes";

ALTER TABLE edu."Students" DROP COLUMN "BloodGroupId";

ALTER TABLE edu."Students" DROP COLUMN "GenderId";

ALTER TABLE edu."Students" DROP COLUMN "MaritalStatusId";

ALTER TABLE edu."FeeStructures" DROP COLUMN "FrequencyTypeId";

CREATE TABLE edu."InboxMessages" (
    "Id" uuid NOT NULL,
    "OrgUnitId" uuid NOT NULL,
    "OrgBranchId" uuid NOT NULL,
    "MessageId" uuid NOT NULL,
    "MessageType" character varying(400) NOT NULL,
    "Consumer" character varying(200) NOT NULL,
    "CorrelationId" character varying(100),
    "CausationId" character varying(100),
    "Status" integer NOT NULL,
    "ReceivedAt" timestamp with time zone NOT NULL,
    "ProcessedAt" timestamp with time zone,
    "AttemptCount" integer NOT NULL,
    "LastErrorCode" character varying(100),
    "LastError" character varying(2000),
    "CurrentLeaseId" character varying(100),
    "LockedUntil" timestamp with time zone,
    "IsActive" boolean NOT NULL,
    "IsDeleted" boolean NOT NULL,
    "IsLocked" boolean NOT NULL,
    "CreatedDate" timestamp with time zone NOT NULL,
    "CreatedBy" uuid NOT NULL,
    CONSTRAINT "PK_InboxMessages" PRIMARY KEY ("Id")
);

CREATE TABLE edu."MessageRoutes" (
    "Id" uuid NOT NULL,
    "MessageType" character varying(400) NOT NULL,
    "Direction" integer NOT NULL,
    "Provider" integer NOT NULL,
    "Destination" character varying(500),
    "Priority" integer NOT NULL,
    "Enabled" boolean NOT NULL,
    "MaxAttempts" integer NOT NULL,
    "EffectiveFrom" timestamp with time zone,
    "EffectiveTo" timestamp with time zone,
    "IsActive" boolean NOT NULL,
    "IsDeleted" boolean NOT NULL,
    "IsLocked" boolean NOT NULL,
    "CreatedDate" timestamp with time zone NOT NULL,
    "CreatedBy" uuid NOT NULL,
    CONSTRAINT "PK_MessageRoutes" PRIMARY KEY ("Id")
);

CREATE TABLE edu."OrgBranches" (
    "Id" uuid NOT NULL,
    "OrgUnitId" uuid NOT NULL,
    "OrgBranchIdRef" uuid NOT NULL,
    "Name" character varying(200),
    "CountryId" integer NOT NULL,
    "TimeZoneId" character varying(100),
    "ApplyDemoSeed" boolean NOT NULL,
    "SeedApplied" boolean NOT NULL,
    "SeedAppliedAt" timestamp with time zone,
    "SeedStatusEnum" integer NOT NULL,
    "Status" text,
    "SeedRequestedAt" timestamp with time zone,
    "SeedNextAttemptAt" timestamp with time zone,
    "IsActive" boolean NOT NULL,
    "IsDeleted" boolean NOT NULL,
    "IsLocked" boolean NOT NULL,
    "CreatedDate" timestamp with time zone NOT NULL,
    "CreatedBy" uuid NOT NULL,
    CONSTRAINT "PK_OrgBranches" PRIMARY KEY ("Id")
);

CREATE TABLE edu."OrgMembers" (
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

CREATE TABLE edu."OrgUnits" (
    "Id" uuid NOT NULL,
    "OrgIdRef" uuid NOT NULL,
    CONSTRAINT "PK_OrgUnits" PRIMARY KEY ("Id")
);

CREATE TABLE edu."OrgUsers" (
    "Id" uuid NOT NULL,
    "ExternalUserRef" uuid NOT NULL,
    "Name" character varying(200),
    "Email" character varying(200),
    "MobileNo" character varying(30),
    CONSTRAINT "PK_OrgUsers" PRIMARY KEY ("Id")
);

CREATE TABLE edu."OutboxMessages" (
    "Id" uuid NOT NULL,
    "MessageId" uuid NOT NULL,
    "MessageType" character varying(400) NOT NULL,
    "Destination" character varying(200) NOT NULL,
    "OrgUnitId" uuid NOT NULL,
    "OrgBranchId" uuid NOT NULL,
    "CorrelationId" character varying(100),
    "CausationId" character varying(100),
    "IdempotencyKey" character varying(300),
    "Payload" jsonb NOT NULL,
    "Priority" integer NOT NULL,
    "Status" integer NOT NULL DEFAULT 1,
    "RetryCount" integer NOT NULL,
    "MaxAttempts" integer NOT NULL,
    "ProcessedAt" timestamp with time zone,
    "NextRetryAt" timestamp with time zone,
    "ErrorMessage" character varying(500),
    "CreatedAt" timestamp with time zone NOT NULL,
    "LeaseId" character varying(100),
    "LockedUntil" timestamp with time zone,
    "IsActive" boolean NOT NULL,
    "IsDeleted" boolean NOT NULL,
    "IsLocked" boolean NOT NULL,
    "CreatedDate" timestamp with time zone NOT NULL,
    "CreatedBy" uuid NOT NULL,
    CONSTRAINT "PK_OutboxMessages" PRIMARY KEY ("Id")
);

CREATE INDEX "IX_InboxMessages_Reclaim" ON edu."InboxMessages" ("Status", "LockedUntil");

CREATE UNIQUE INDEX "UX_InboxMessages_Dedup" ON edu."InboxMessages" ("OrgUnitId", "OrgBranchId", "MessageId", "Consumer");

CREATE INDEX "IX_MessageRoutes_Resolve" ON edu."MessageRoutes" ("MessageType", "Direction", "Enabled");

CREATE UNIQUE INDEX "IX_OrgBranches_OrgUnitId_OrgBranchIdRef" ON edu."OrgBranches" ("OrgUnitId", "OrgBranchIdRef") WHERE "IsDeleted" = false;

CREATE UNIQUE INDEX "IX_OrgMembers_OrgUserId_OrgUnitId" ON edu."OrgMembers" ("OrgUserId", "OrgUnitId") WHERE "IsDeleted" = false;

CREATE UNIQUE INDEX "IX_OrgUnits_OrgIdRef" ON edu."OrgUnits" ("OrgIdRef");

CREATE UNIQUE INDEX "IX_OrgUsers_ExternalUserRef" ON edu."OrgUsers" ("ExternalUserRef");

CREATE INDEX "IX_OutboxMessages_ClaimPending" ON edu."OutboxMessages" ("Status", "NextRetryAt", "LockedUntil", "Priority", "CreatedAt");

CREATE INDEX "IX_OutboxMessages_Destination" ON edu."OutboxMessages" ("Destination");

CREATE UNIQUE INDEX "UX_OutboxMessages_IdempotencyKey" ON edu."OutboxMessages" ("IdempotencyKey") WHERE "IdempotencyKey" IS NOT NULL;

INSERT INTO edu."__MigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261216141121_1_0_2', '10.0.16');

COMMIT;

