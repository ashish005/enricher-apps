DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'tms') THEN
        CREATE SCHEMA tms;
    END IF;
END $EF$;
CREATE TABLE IF NOT EXISTS tms."__MigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___MigrationsHistory" PRIMARY KEY ("MigrationId")
);

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'tms') THEN
        CREATE SCHEMA tms;
    END IF;
END $EF$;

CREATE TABLE tms."Courses" (
    "CourseId" uuid NOT NULL,
    "Code" text NOT NULL,
    "Name" text NOT NULL,
    "IsActive" boolean NOT NULL,
    "IsDeleted" boolean NOT NULL,
    "IsLocked" boolean NOT NULL,
    "CreatedDate" timestamp with time zone NOT NULL,
    "CreatedBy" uuid NOT NULL,
    "ModifiedDate" timestamp with time zone,
    "ModifiedBy" uuid,
    "OrgUnitId" uuid NOT NULL,
    "OrgBranchId" uuid NOT NULL,
    CONSTRAINT "PK_Courses" PRIMARY KEY ("CourseId")
);

INSERT INTO tms."__MigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261210182034_1_0_0', '8.0.34');

COMMIT;

