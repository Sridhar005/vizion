using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VizionIQ.Platform.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class InitialPlatformSchema : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "platform");

        migrationBuilder.CreateTable(
            name: "tenants",
            schema: "platform",
            columns: table => new
            {
                Id = table.Column<Guid>(
                    type: "uuid",
                    nullable: false),

                Name = table.Column<string>(
                    type: "character varying(200)",
                    maxLength: 200,
                    nullable: false),

                Status = table.Column<string>(
                    type: "character varying(32)",
                    maxLength: 32,
                    nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey(
                    "PK_tenants",
                    x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "tenant_memberships",
            schema: "platform",
            columns: table => new
            {
                Id = table.Column<Guid>(
                    type: "uuid",
                    nullable: false),

                TenantId = table.Column<Guid>(
                    type: "uuid",
                    nullable: false),

                UserId = table.Column<Guid>(
                    type: "uuid",
                    nullable: false),

                IsActive = table.Column<bool>(
                    type: "boolean",
                    nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey(
                    "PK_tenant_memberships",
                    x => x.Id);

                table.ForeignKey(
                    name: "FK_tenant_memberships_tenants_TenantId",
                    column: x => x.TenantId,
                    principalSchema: "platform",
                    principalTable: "tenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_tenant_memberships_TenantId_UserId",
            schema: "platform",
            table: "tenant_memberships",
            columns: new[] { "TenantId", "UserId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_tenant_memberships_UserId",
            schema: "platform",
            table: "tenant_memberships",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_tenants_Name",
            schema: "platform",
            table: "tenants",
            column: "Name",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "tenant_memberships",
            schema: "platform");

        migrationBuilder.DropTable(
            name: "tenants",
            schema: "platform");
    }
}