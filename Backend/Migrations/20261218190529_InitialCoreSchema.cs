using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ConfecApi.Migrations;

/// <inheritdoc />
public partial class _20261218190529_InitialCoreSchema : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "companies",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Cnpj = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                Plan = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                PlanExpirationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                UserLimit = table.Column<int>(type: "integer", nullable: false),
                Active = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_companies", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "integration_tokens",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                IdCompany = table.Column<int>(type: "integer", nullable: false),
                Token = table.Column<string>(type: "text", nullable: false),
                Description = table.Column<string>(type: "text", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_integration_tokens", x => x.Id);
                table.ForeignKey(
                    name: "FK_integration_tokens_companies_IdCompany",
                    column: x => x.IdCompany,
                    principalTable: "companies",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "logs",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                IdCompany = table.Column<int>(type: "integer", nullable: false),
                Entity = table.Column<string>(type: "text", nullable: false),
                IdEntity = table.Column<int>(type: "integer", nullable: false),
                Camp = table.Column<string>(type: "text", nullable: false),
                OldValue = table.Column<string>(type: "text", nullable: true),
                NewValue = table.Column<string>(type: "text", nullable: true),
                User = table.Column<string>(type: "text", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_logs", x => x.Id);
                table.ForeignKey(
                    name: "FK_logs_companies_IdCompany",
                    column: x => x.IdCompany,
                    principalTable: "companies",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "tenant_configs",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                IdCompany = table.Column<int>(type: "integer", nullable: false),
                WhatsappNumber = table.Column<string>(type: "text", nullable: true),
                WhatsappToken = table.Column<string>(type: "text", nullable: true),
                WhatsappType = table.Column<string>(type: "text", nullable: true),
                Active = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_tenant_configs", x => x.Id);
                table.ForeignKey(
                    name: "FK_tenant_configs_companies_IdCompany",
                    column: x => x.IdCompany,
                    principalTable: "companies",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "users",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                IdCompany = table.Column<int>(type: "integer", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                Email = table.Column<string>(type: "text", nullable: false),
                Password = table.Column<string>(type: "text", nullable: false),
                Role = table.Column<string>(type: "text", nullable: false),
                TemporaryPassword = table.Column<bool>(type: "boolean", nullable: false),
                Active = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                LastLogin = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_users", x => x.Id);
                table.ForeignKey(
                    name: "FK_users_companies_IdCompany",
                    column: x => x.IdCompany,
                    principalTable: "companies",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "user_permissions",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                UserId = table.Column<int>(type: "integer", nullable: false),
                Module = table.Column<string>(type: "text", nullable: false),
                Permission = table.Column<string>(type: "text", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_user_permissions", x => x.Id);
                table.ForeignKey(
                    name: "FK_user_permissions_users_UserId",
                    column: x => x.UserId,
                    principalTable: "users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_companies_Cnpj",
            table: "companies",
            column: "Cnpj",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "idx_integration_tokens_token",
            table: "integration_tokens",
            column: "Token",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_integration_tokens_IdCompany",
            table: "integration_tokens",
            column: "IdCompany");

        migrationBuilder.CreateIndex(
            name: "idx_logs_company",
            table: "logs",
            column: "IdCompany");

        migrationBuilder.CreateIndex(
            name: "idx_logs_entidade",
            table: "logs",
            column: "Entity");

        migrationBuilder.CreateIndex(
            name: "idx_logs_usuario",
            table: "logs",
            column: "User");

        migrationBuilder.CreateIndex(
            name: "idx_tenant_configs_company",
            table: "tenant_configs",
            column: "IdCompany");

        migrationBuilder.CreateIndex(
            name: "idx_user_permission",
            table: "user_permissions",
            columns: new[] { "UserId", "Module" });

        migrationBuilder.CreateIndex(
            name: "idx_users_company",
            table: "users",
            column: "IdCompany");

        migrationBuilder.CreateIndex(
            name: "idx_users_email",
            table: "users",
            column: "Email",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "integration_tokens");

        migrationBuilder.DropTable(
            name: "logs");

        migrationBuilder.DropTable(
            name: "tenant_configs");

        migrationBuilder.DropTable(
            name: "user_permissions");

        migrationBuilder.DropTable(
            name: "users");

        migrationBuilder.DropTable(
            name: "companies");
    }
}
