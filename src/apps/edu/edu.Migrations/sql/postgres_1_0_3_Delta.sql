START TRANSACTION;
ALTER TABLE edu."OutboxMessages" ADD "Provider" integer NOT NULL DEFAULT 0;

INSERT INTO edu."__MigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261216184713_1_0_3', '10.0.16');

COMMIT;

