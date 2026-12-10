BEGIN TRANSACTION;
ALTER TABLE "Clientes" ADD "Ativo" INTEGER NOT NULL DEFAULT 1;

ALTER TABLE "Servicos" ADD "Ativo" INTEGER NOT NULL DEFAULT 1;

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261210215510_AdicionarExclusaoLogica', '10.0.15');

COMMIT;

