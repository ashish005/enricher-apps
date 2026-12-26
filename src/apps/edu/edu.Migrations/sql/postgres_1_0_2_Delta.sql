START TRANSACTION;
ALTER TABLE edu."OrgSessions" ALTER COLUMN "StartDate" TYPE date;

ALTER TABLE edu."OrgSessions" ALTER COLUMN "EndDate" TYPE date;

ALTER TABLE edu."OrgBatches" ALTER COLUMN "StartDate" TYPE date;

INSERT INTO edu."__MigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261226064359_1_0_2', '10.0.16');

COMMIT;

