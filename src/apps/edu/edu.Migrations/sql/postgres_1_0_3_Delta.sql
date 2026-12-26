START TRANSACTION;
ALTER TABLE edu."StudyStreamTypes" DROP COLUMN "CountryId";

ALTER TABLE edu."StudyProgramTypes" DROP COLUMN "CountryId";

ALTER TABLE edu."StudyLevelTypes" DROP COLUMN "CountryId";

ALTER TABLE edu."FeeTypes" DROP COLUMN "CountryId";

ALTER TABLE edu."Courses" DROP COLUMN "CountryId";

INSERT INTO edu."__MigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261226070056_1_0_3', '10.0.16');

COMMIT;

