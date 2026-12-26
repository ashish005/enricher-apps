START TRANSACTION;
ALTER TABLE edu."StudyDegreeTypes" DROP COLUMN "CountryId";

ALTER TABLE edu."StudyBoardTypes" DROP COLUMN "CountryId";

ALTER TABLE edu."OrgBranches" DROP COLUMN "CountryId";

ALTER TABLE edu."OrgBranches" ADD "CountryCode" character varying(20) NOT NULL DEFAULT '';

INSERT INTO edu."__MigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261226181115_1_0_4', '10.0.16');

COMMIT;

