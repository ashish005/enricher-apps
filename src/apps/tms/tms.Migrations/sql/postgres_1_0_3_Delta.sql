START TRANSACTION;
ALTER TABLE tms."OrgBranches" DROP COLUMN "SeedStatus";

ALTER TABLE tms."OrgBranches" ADD "ApplyDemoSeed" boolean NOT NULL DEFAULT FALSE;

ALTER TABLE tms."OrgBranches" ADD "SeedNextAttemptAt" timestamp with time zone;

ALTER TABLE tms."OrgBranches" ADD "SeedRequestedAt" timestamp with time zone;

ALTER TABLE tms."OrgBranches" ADD "SeedStatusEnum" integer NOT NULL DEFAULT 0;

ALTER TABLE tms."OrgBranches" ADD "Status" text;

CREATE TABLE tms."OutboxMessages" (
    "Id" uuid NOT NULL,
    "MessageType" character varying(200) NOT NULL,
    "Destination" character varying(200) NOT NULL,
    "Payload" jsonb NOT NULL,
    "Priority" integer NOT NULL,
    "Status" integer NOT NULL DEFAULT 1,
    "RetryCount" integer NOT NULL,
    "ProcessedAt" timestamp with time zone,
    "ErrorMessage" character varying(500),
    "CreatedAt" timestamp with time zone NOT NULL,
    "NextRetryAt" timestamp with time zone,
    "IsActive" boolean NOT NULL,
    "IsDeleted" boolean NOT NULL,
    "IsLocked" boolean NOT NULL,
    "CreatedDate" timestamp with time zone NOT NULL,
    "CreatedBy" uuid NOT NULL,
    CONSTRAINT "PK_OutboxMessages" PRIMARY KEY ("Id")
);

CREATE INDEX "IX_OutboxMessages_FetchPending" ON tms."OutboxMessages" ("Destination", "Status", "NextRetryAt", "Priority", "CreatedAt");

INSERT INTO tms."__MigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261216112834_1_0_3', '10.0.16');

COMMIT;

