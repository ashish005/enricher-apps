START TRANSACTION;
ALTER TABLE tms."OutboxMessages" ADD "Provider" integer NOT NULL DEFAULT 0;

INSERT INTO tms."__MigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261216184636_1_0_5', '10.0.16');

COMMIT;

