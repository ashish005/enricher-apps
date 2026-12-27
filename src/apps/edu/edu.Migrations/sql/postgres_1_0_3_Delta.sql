START TRANSACTION;
ALTER TABLE edu."UserReservationCategoryTypes" ADD "Code" text;

ALTER TABLE edu."StudyStreamTypes" ADD "Code" text;

ALTER TABLE edu."StudyProgramTypes" ADD "Code" text;

ALTER TABLE edu."StudyModeTypes" ADD "Code" text;

ALTER TABLE edu."StudyLevelTypes" ADD "Code" text;

ALTER TABLE edu."StudyDegreeTypes" ADD "Code" text;

ALTER TABLE edu."StudyBoardTypes" ADD "Code" text;

ALTER TABLE edu."OrgSessions" ADD "Code" text;

ALTER TABLE edu."OrgClassSections" ADD "Code" text;

ALTER TABLE edu."OrgClasses" ADD "Code" text;

ALTER TABLE edu."OrgBatches" ADD "Code" text;

ALTER TABLE edu."FeeTypes" ADD "Code" text;

ALTER TABLE edu."FeePlans" ADD "Code" text;

ALTER TABLE edu."FeePenalityTypes" ADD "Code" text;

ALTER TABLE edu."FeeConcessionTypes" ADD "Code" text;

INSERT INTO edu."__MigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261227150908_1_0_3', '10.0.16');

COMMIT;

