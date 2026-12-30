DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'platform') THEN
        CREATE SCHEMA platform;
    END IF;
END $EF$;
CREATE TABLE IF NOT EXISTS platform."__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM platform."__EFMigrationsHistory" WHERE "MigrationId" = '20261228135013_InitialPlatformSchema') THEN
        IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'platform') THEN
            CREATE SCHEMA platform;
        END IF;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM platform."__EFMigrationsHistory" WHERE "MigrationId" = '20261228135013_InitialPlatformSchema') THEN
    CREATE TABLE platform.tenants (
        "Id" uuid NOT NULL,
        "Name" character varying(200) NOT NULL,
        "Status" character varying(32) NOT NULL,
        CONSTRAINT "PK_tenants" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM platform."__EFMigrationsHistory" WHERE "MigrationId" = '20261228135013_InitialPlatformSchema') THEN
    CREATE TABLE platform.tenant_memberships (
        "Id" uuid NOT NULL,
        "TenantId" uuid NOT NULL,
        "UserId" uuid NOT NULL,
        "IsActive" boolean NOT NULL,
        CONSTRAINT "PK_tenant_memberships" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_tenant_memberships_tenants_TenantId" FOREIGN KEY ("TenantId") REFERENCES platform.tenants ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM platform."__EFMigrationsHistory" WHERE "MigrationId" = '20261228135013_InitialPlatformSchema') THEN
    CREATE UNIQUE INDEX "IX_tenant_memberships_TenantId_UserId" ON platform.tenant_memberships ("TenantId", "UserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM platform."__EFMigrationsHistory" WHERE "MigrationId" = '20261228135013_InitialPlatformSchema') THEN
    CREATE INDEX "IX_tenant_memberships_UserId" ON platform.tenant_memberships ("UserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM platform."__EFMigrationsHistory" WHERE "MigrationId" = '20261228135013_InitialPlatformSchema') THEN
    CREATE UNIQUE INDEX "IX_tenants_Name" ON platform.tenants ("Name");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM platform."__EFMigrationsHistory" WHERE "MigrationId" = '20261228135013_InitialPlatformSchema') THEN
    INSERT INTO platform."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261228135013_InitialPlatformSchema', '10.0.0');
    END IF;
END $EF$;
COMMIT;
