START TRANSACTION;
ALTER TABLE edu."Transports" DROP COLUMN "VendorId";

ALTER TABLE edu."Students" DROP COLUMN "NationalityId";

ALTER TABLE edu."Transports" ADD "OrgBranchId" uuid NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';

ALTER TABLE edu."Students" ALTER COLUMN "RegistrationNo" DROP NOT NULL;

ALTER TABLE edu."Students" ALTER COLUMN "ExternalSubject" TYPE character varying(100);

ALTER TABLE edu."Students" ALTER COLUMN "ExternalAccountRef" TYPE character varying(100);

ALTER TABLE edu."Students" ADD "OrgBranchId" uuid NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';

ALTER TABLE edu."StudentBatches" ADD "OrgBranchId" uuid NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';

ALTER TABLE edu."Periods" ADD "OrgBranchId" uuid NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';

ALTER TABLE edu."OrgSessions" ALTER COLUMN "Code" TYPE character varying(20);

ALTER TABLE edu."OrgSessions" ADD "OrgBranchId" uuid NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';

ALTER TABLE edu."OrgClassSections" ALTER COLUMN "Name" TYPE character varying(100);

ALTER TABLE edu."OrgClassSections" ALTER COLUMN "Code" TYPE character varying(20);

ALTER TABLE edu."OrgClassSections" ADD "OrgBranchId" uuid NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';

ALTER TABLE edu."FeeStructureSchedules" ADD "OrgBranchId" uuid NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';

ALTER TABLE edu."FeeStructures" ADD "OrgBranchId" uuid NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';

ALTER TABLE edu."FeeChallans" ALTER COLUMN "ChallanNo" TYPE character varying(60);

ALTER TABLE edu."FeeChallans" ADD "OrgBranchId" uuid NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';

ALTER TABLE edu."FeeChallanReceipts" ADD "OrgBranchId" uuid NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';

ALTER TABLE edu."FeeChallanDetails" ADD "OrgBranchId" uuid NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';

INSERT INTO edu."__MigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261227220230_1_0_4', '10.0.16');

COMMIT;

