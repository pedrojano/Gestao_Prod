using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ConfecApi.Migrations;

/// <inheritdoc />
public partial class _20261219022456_AddCatalogSchema : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "fabric_types",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CompanyId = table.Column<int>(type: "integer", nullable: false),
                Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Description = table.Column<string>(type: "text", nullable: true),
                Unit = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                Active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                LegacyId = table.Column<int>(type: "integer", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_fabric_types", x => x.Id);
                table.ForeignKey(
                    name: "FK_fabric_types_companies_CompanyId",
                    column: x => x.CompanyId,
                    principalTable: "companies",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "fabrics",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CompanyId = table.Column<int>(type: "integer", nullable: false),
                ParentFabricId = table.Column<int>(type: "integer", nullable: true),
                Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Color = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                PrintPattern = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                Price = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                Unit = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                Description = table.Column<string>(type: "text", nullable: true),
                Active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_fabrics", x => x.Id);
                table.ForeignKey(
                    name: "FK_fabrics_companies_CompanyId",
                    column: x => x.CompanyId,
                    principalTable: "companies",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_fabrics_fabrics_ParentFabricId",
                    column: x => x.ParentFabricId,
                    principalTable: "fabrics",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "garment_model_types",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CompanyId = table.Column<int>(type: "integer", nullable: false),
                Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_garment_model_types", x => x.Id);
                table.ForeignKey(
                    name: "FK_garment_model_types_companies_CompanyId",
                    column: x => x.CompanyId,
                    principalTable: "companies",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "garment_models",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CompanyId = table.Column<int>(type: "integer", nullable: false),
                Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                Type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                StockThreshold = table.Column<int>(type: "integer", nullable: false, defaultValue: 50),
                SewingLaborCost = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true, defaultValue: 0m),
                CuttingLaborCost = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true, defaultValue: 0m),
                TotalCost = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false, defaultValue: 0.00m),
                Active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                ImageUrl = table.Column<string>(type: "text", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_garment_models", x => x.Id);
                table.ForeignKey(
                    name: "FK_garment_models_companies_CompanyId",
                    column: x => x.CompanyId,
                    principalTable: "companies",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "packaging_items",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CompanyId = table.Column<int>(type: "integer", nullable: false),
                Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Unit = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                CostPrice = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false, defaultValue: 0.00m),
                Active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_packaging_items", x => x.Id);
                table.ForeignKey(
                    name: "FK_packaging_items_companies_CompanyId",
                    column: x => x.CompanyId,
                    principalTable: "companies",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "suppliers",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CompanyId = table.Column<int>(type: "integer", nullable: false),
                Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                WhatsappNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                Active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_suppliers", x => x.Id);
                table.ForeignKey(
                    name: "FK_suppliers_companies_CompanyId",
                    column: x => x.CompanyId,
                    principalTable: "companies",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "trims",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CompanyId = table.Column<int>(type: "integer", nullable: false),
                Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Unit = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                CostPrice = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false, defaultValue: 0.00m),
                Active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_trims", x => x.Id);
                table.ForeignKey(
                    name: "FK_trims_companies_CompanyId",
                    column: x => x.CompanyId,
                    principalTable: "companies",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "fabric_variations",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CompanyId = table.Column<int>(type: "integer", nullable: false),
                FabricTypeId = table.Column<int>(type: "integer", nullable: false),
                Color = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                PrintPattern = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                Price = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                Active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                LegacyId = table.Column<int>(type: "integer", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_fabric_variations", x => x.Id);
                table.ForeignKey(
                    name: "FK_fabric_variations_companies_CompanyId",
                    column: x => x.CompanyId,
                    principalTable: "companies",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_fabric_variations_fabric_types_FabricTypeId",
                    column: x => x.FabricTypeId,
                    principalTable: "fabric_types",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "garment_model_fabrics",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                GarmentModelId = table.Column<int>(type: "integer", nullable: false),
                FabricId = table.Column<int>(type: "integer", nullable: false),
                FabricTypeId = table.Column<int>(type: "integer", nullable: true),
                ConsumptionPerUnit = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                Unit = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_garment_model_fabrics", x => x.Id);
                table.ForeignKey(
                    name: "FK_garment_model_fabrics_fabric_types_FabricTypeId",
                    column: x => x.FabricTypeId,
                    principalTable: "fabric_types",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_garment_model_fabrics_fabrics_FabricId",
                    column: x => x.FabricId,
                    principalTable: "fabrics",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_garment_model_fabrics_garment_models_GarmentModelId",
                    column: x => x.GarmentModelId,
                    principalTable: "garment_models",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "garment_model_packagings",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                GarmentModelId = table.Column<int>(type: "integer", nullable: false),
                PackagingItemId = table.Column<int>(type: "integer", nullable: false),
                ConsumptionPerUnit = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                Unit = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_garment_model_packagings", x => x.Id);
                table.ForeignKey(
                    name: "FK_garment_model_packagings_garment_models_GarmentModelId",
                    column: x => x.GarmentModelId,
                    principalTable: "garment_models",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_garment_model_packagings_packaging_items_PackagingItemId",
                    column: x => x.PackagingItemId,
                    principalTable: "packaging_items",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "garment_model_trims",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                GarmentModelId = table.Column<int>(type: "integer", nullable: false),
                TrimId = table.Column<int>(type: "integer", nullable: false),
                ConsumptionPerUnit = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                Unit = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_garment_model_trims", x => x.Id);
                table.ForeignKey(
                    name: "FK_garment_model_trims_garment_models_GarmentModelId",
                    column: x => x.GarmentModelId,
                    principalTable: "garment_models",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_garment_model_trims_trims_TrimId",
                    column: x => x.TrimId,
                    principalTable: "trims",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "trim_suppliers",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                TrimId = table.Column<int>(type: "integer", nullable: false),
                SupplierId = table.Column<int>(type: "integer", nullable: false),
                UnitPrice = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                Unit = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                EffectiveDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                Active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_trim_suppliers", x => x.Id);
                table.ForeignKey(
                    name: "FK_trim_suppliers_suppliers_SupplierId",
                    column: x => x.SupplierId,
                    principalTable: "suppliers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_trim_suppliers_trims_TrimId",
                    column: x => x.TrimId,
                    principalTable: "trims",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "idx_fabric_types_company",
            table: "fabric_types",
            column: "CompanyId");

        migrationBuilder.CreateIndex(
            name: "uniq_fabric_types_company_name",
            table: "fabric_types",
            columns: new[] { "CompanyId", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "idx_fabric_variations_company",
            table: "fabric_variations",
            column: "CompanyId");

        migrationBuilder.CreateIndex(
            name: "idx_fabric_variations_type",
            table: "fabric_variations",
            column: "FabricTypeId");

        migrationBuilder.CreateIndex(
            name: "uniq_fabric_variations_type_color_print",
            table: "fabric_variations",
            columns: new[] { "FabricTypeId", "Color", "PrintPattern" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "idx_fabrics_company",
            table: "fabrics",
            column: "CompanyId");

        migrationBuilder.CreateIndex(
            name: "IX_fabrics_ParentFabricId",
            table: "fabrics",
            column: "ParentFabricId");

        migrationBuilder.CreateIndex(
            name: "idx_garment_model_fabrics_fabric",
            table: "garment_model_fabrics",
            column: "FabricId");

        migrationBuilder.CreateIndex(
            name: "idx_garment_model_fabrics_model",
            table: "garment_model_fabrics",
            column: "GarmentModelId");

        migrationBuilder.CreateIndex(
            name: "idx_garment_model_fabrics_type",
            table: "garment_model_fabrics",
            column: "FabricTypeId");

        migrationBuilder.CreateIndex(
            name: "idx_garment_model_packagings_model",
            table: "garment_model_packagings",
            column: "GarmentModelId");

        migrationBuilder.CreateIndex(
            name: "IX_garment_model_packagings_PackagingItemId",
            table: "garment_model_packagings",
            column: "PackagingItemId");

        migrationBuilder.CreateIndex(
            name: "idx_garment_model_trims_model",
            table: "garment_model_trims",
            column: "GarmentModelId");

        migrationBuilder.CreateIndex(
            name: "IX_garment_model_trims_TrimId",
            table: "garment_model_trims",
            column: "TrimId");

        migrationBuilder.CreateIndex(
            name: "idx_garment_model_types_company",
            table: "garment_model_types",
            column: "CompanyId");

        migrationBuilder.CreateIndex(
            name: "idx_garment_models_company",
            table: "garment_models",
            column: "CompanyId");

        migrationBuilder.CreateIndex(
            name: "uniq_garment_models_company_code",
            table: "garment_models",
            columns: new[] { "CompanyId", "Code" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "idx_packaging_items_company",
            table: "packaging_items",
            column: "CompanyId");

        migrationBuilder.CreateIndex(
            name: "idx_suppliers_company",
            table: "suppliers",
            column: "CompanyId");

        migrationBuilder.CreateIndex(
            name: "idx_trim_suppliers_supplier",
            table: "trim_suppliers",
            column: "SupplierId");

        migrationBuilder.CreateIndex(
            name: "idx_trim_suppliers_trim",
            table: "trim_suppliers",
            column: "TrimId");

        migrationBuilder.CreateIndex(
            name: "idx_trims_company",
            table: "trims",
            column: "CompanyId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "fabric_variations");

        migrationBuilder.DropTable(
            name: "garment_model_fabrics");

        migrationBuilder.DropTable(
            name: "garment_model_packagings");

        migrationBuilder.DropTable(
            name: "garment_model_trims");

        migrationBuilder.DropTable(
            name: "garment_model_types");

        migrationBuilder.DropTable(
            name: "trim_suppliers");

        migrationBuilder.DropTable(
            name: "fabric_types");

        migrationBuilder.DropTable(
            name: "fabrics");

        migrationBuilder.DropTable(
            name: "packaging_items");

        migrationBuilder.DropTable(
            name: "garment_models");

        migrationBuilder.DropTable(
            name: "suppliers");

        migrationBuilder.DropTable(
            name: "trims");
    }
}
