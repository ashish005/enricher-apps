START TRANSACTION;
DROP INDEX tms."IX_OutboxMessages_FetchPending";

ALTER TABLE tms."OutboxMessages" ALTER COLUMN "MessageType" TYPE character varying(400);

ALTER TABLE tms."OutboxMessages" ADD "CausationId" character varying(100);

ALTER TABLE tms."OutboxMessages" ADD "CorrelationId" character varying(100);

ALTER TABLE tms."OutboxMessages" ADD "IdempotencyKey" character varying(300);

ALTER TABLE tms."OutboxMessages" ADD "LeaseId" character varying(100);

ALTER TABLE tms."OutboxMessages" ADD "LockedUntil" timestamp with time zone;

ALTER TABLE tms."OutboxMessages" ADD "MaxAttempts" integer NOT NULL DEFAULT 0;

ALTER TABLE tms."OutboxMessages" ADD "MessageId" uuid NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';

ALTER TABLE tms."OutboxMessages" ADD "OrgBranchId" uuid NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';

ALTER TABLE tms."OutboxMessages" ADD "OrgUnitId" uuid NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';

CREATE TABLE tms."InboxMessages" (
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

CREATE TABLE tms."MessageRoutes" (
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

CREATE INDEX "IX_OutboxMessages_ClaimPending" ON tms."OutboxMessages" ("Status", "NextRetryAt", "LockedUntil", "Priority", "CreatedAt");

CREATE INDEX "IX_OutboxMessages_Destination" ON tms."OutboxMessages" ("Destination");

CREATE UNIQUE INDEX "UX_OutboxMessages_IdempotencyKey" ON tms."OutboxMessages" ("IdempotencyKey") WHERE "IdempotencyKey" IS NOT NULL;

CREATE INDEX "IX_InboxMessages_Reclaim" ON tms."InboxMessages" ("Status", "LockedUntil");

CREATE UNIQUE INDEX "UX_InboxMessages_Dedup" ON tms."InboxMessages" ("OrgUnitId", "OrgBranchId", "MessageId", "Consumer");

CREATE INDEX "IX_MessageRoutes_Resolve" ON tms."MessageRoutes" ("MessageType", "Direction", "Enabled");

INSERT INTO tms."__MigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261216141038_1_0_4', '10.0.16');

COMMIT;

