START TRANSACTION;
ALTER TABLE edu."Vechiles" ALTER COLUMN "RoadTaxDueOn" TYPE date;

ALTER TABLE edu."Vechiles" ALTER COLUMN "InsuranceDueOn" TYPE date;
ALTER TABLE edu."Vechiles" ALTER COLUMN "InsuranceDueOn" DROP NOT NULL;

ALTER TABLE edu."Students" ALTER COLUMN "RegistrationDate" TYPE date;
ALTER TABLE edu."Students" ALTER COLUMN "RegistrationDate" DROP NOT NULL;

ALTER TABLE edu."Students" ALTER COLUMN "DOB" TYPE date;
ALTER TABLE edu."Students" ALTER COLUMN "DOB" DROP NOT NULL;

ALTER TABLE edu."StudentBatches" ALTER COLUMN "EnrollmentDate" TYPE date;
ALTER TABLE edu."StudentBatches" ALTER COLUMN "EnrollmentDate" DROP NOT NULL;

ALTER TABLE edu."OrgBranches" ALTER COLUMN "CountryCode" DROP NOT NULL;

ALTER TABLE edu."FeeChallans" ALTER COLUMN "DueDate" TYPE date;

ALTER TABLE edu."Courses" ALTER COLUMN "AccreditationDate" TYPE date;

INSERT INTO edu."__MigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261227064603_1_0_2', '10.0.16');

COMMIT;

