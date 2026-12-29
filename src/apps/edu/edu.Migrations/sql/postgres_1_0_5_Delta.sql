START TRANSACTION;
DROP TABLE edu."OrgMembers";

DROP TABLE edu."OrgUnits";

DROP TABLE edu."OrgUsers";

ALTER TABLE edu."OrgBranches" RENAME COLUMN "OrgUnitId" TO "OrgUnitIdRef";

ALTER INDEX edu."IX_OrgBranches_OrgUnitId_OrgBranchIdRef" RENAME TO "IX_OrgBranches_OrgUnitIdRef_OrgBranchIdRef";

INSERT INTO edu."__MigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261229040938_1_0_5', '10.0.16');

COMMIT;

