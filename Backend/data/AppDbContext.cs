using ConfecApi.Models.Catalog.Fabrics;
using ConfecApi.Models.Catalog.Packaging;
using ConfecApi.Models.Catalog.Styles;
using ConfecApi.Models.Catalog.Suppliers;
using ConfecApi.Models.Catalog.Trims;
using ConfecApi.Models.Core.Audit;
using ConfecApi.Models.Core.Identity;
using ConfecApi.Models.Core.Integration;
using ConfecApi.Models.Core.Tenants;
using Microsoft.EntityFrameworkCore;

namespace ConfecApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<Company> Companies => Set<Company>();
    public DbSet<User> Users => Set<User>();
    public DbSet<UserPermission> UserPermissions => Set<UserPermission>();
    public DbSet<TenantConfig> TenantConfigs => Set<TenantConfig>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<IntegrationToken> IntegrationTokens => Set<IntegrationToken>();
    public DbSet<Trim> Trims => Set<Trim>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<TrimSupplier> TrimSuppliers => Set<TrimSupplier>();
    public DbSet<GarmentModelType> GarmentModelTypes => Set<GarmentModelType>();
    public DbSet<GarmentModel> GarmentModels => Set<GarmentModel>();
    public DbSet<GarmentModelTrim> GarmentModelTrims => Set<GarmentModelTrim>();
    public DbSet<Fabric> Fabrics => Set<Fabric>();
    public DbSet<FabricType> FabricTypes => Set<FabricType>();
    public DbSet<FabricVariation> FabricVariations => Set<FabricVariation>();
    public DbSet<GarmentModelFabric> GarmentModelFabrics => Set<GarmentModelFabric>();
    public DbSet<PackagingItem> PackagingItems => Set<PackagingItem>();
    public DbSet<GarmentModelPackaging> GarmentModelPackagings => Set<GarmentModelPackaging>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Company>(e =>
        {
            e.ToTable("companies");
            e.HasIndex(x => x.Cnpj).IsUnique();
            e.Property(x => x.Name).HasMaxLength(255);
            e.Property(x => x.Cnpj).HasMaxLength(20);
            e.Property(x => x.Plan).HasMaxLength(50);
        });

        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("users");
            e.HasIndex(x => x.Email).IsUnique();
            e.HasIndex(x => x.IdCompany).HasDatabaseName("idx_users_company");
            e.HasIndex(x => x.Email).HasDatabaseName("idx_users_email");
            e.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.IdCompany);
        });

        modelBuilder.Entity<UserPermission>(e =>
        {
            e.ToTable("user_permissions");
            e.HasIndex(x => new { x.UserId, x.Module }).HasDatabaseName("idx_user_permission");
            e.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TenantConfig>(e =>
        {
            e.ToTable("tenant_configs");
            e.HasIndex(x => x.IdCompany).HasDatabaseName("idx_tenant_configs_company");
            e.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.IdCompany);
        });

        modelBuilder.Entity<AuditLog>(e =>
        {
            e.ToTable("logs");
            e.HasIndex(x => x.IdCompany).HasDatabaseName("idx_logs_company");
            e.HasIndex(x => x.Entity).HasDatabaseName("idx_logs_entidade");
            e.HasIndex(x => x.User).HasDatabaseName("idx_logs_usuario");
            e.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.IdCompany);
        });

        modelBuilder.Entity<IntegrationToken>(e =>
        {
            e.ToTable("integration_tokens");
            e.HasIndex(x => x.Token).IsUnique().HasDatabaseName("idx_integration_tokens_token");
            e.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.IdCompany);
        });

        modelBuilder.Entity<Trim>(e =>
        {
            e.ToTable("trims");
            e.Property(x => x.Name).HasMaxLength(255);
            e.Property(x => x.Unit).HasMaxLength(50);
            e.Property(x => x.CostPrice).HasPrecision(10, 2).HasDefaultValue(0.00m);
            e.Property(x => x.Active).HasDefaultValue(true);
            e.HasOne(x => x.Company)
                .WithMany()
                .HasForeignKey(x => x.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => x.CompanyId).HasDatabaseName("idx_trims_company");
        });

        modelBuilder.Entity<Supplier>(e =>
        {
            e.ToTable("suppliers");
            e.Property(x => x.Name).HasMaxLength(255);
            e.Property(x => x.WhatsappNumber).HasMaxLength(20);
            e.Property(x => x.Active).HasDefaultValue(true);
            e.HasOne(x => x.Company)
                .WithMany()
                .HasForeignKey(x => x.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => x.CompanyId).HasDatabaseName("idx_suppliers_company");
        });

        modelBuilder.Entity<TrimSupplier>(e =>
        {
            e.ToTable("trim_suppliers");
            e.Property(x => x.UnitPrice).HasPrecision(10, 2);
            e.Property(x => x.Unit).HasMaxLength(50);
            e.Property(x => x.Active).HasDefaultValue(true);
            e.HasOne(x => x.Trim)
                .WithMany(x => x.Suppliers)
                .HasForeignKey(x => x.TrimId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Supplier)
                .WithMany(x => x.TrimSuppliers)
                .HasForeignKey(x => x.SupplierId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(x => x.TrimId).HasDatabaseName("idx_trim_suppliers_trim");
            e.HasIndex(x => x.SupplierId).HasDatabaseName("idx_trim_suppliers_supplier");
        });

        modelBuilder.Entity<GarmentModelType>(e =>
        {
            e.ToTable("garment_model_types");
            e.Property(x => x.Name).HasMaxLength(100);
            e.HasOne(x => x.Company)
                .WithMany()
                .HasForeignKey(x => x.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => x.CompanyId).HasDatabaseName("idx_garment_model_types_company");
        });

        modelBuilder.Entity<GarmentModel>(e =>
        {
            e.ToTable("garment_models");
            e.Property(x => x.Name).HasMaxLength(255);
            e.Property(x => x.Code).HasMaxLength(50);
            e.Property(x => x.Type).HasMaxLength(50);
            e.Property(x => x.StockThreshold).HasDefaultValue(50);
            e.Property(x => x.SewingLaborCost).HasPrecision(10, 2).HasDefaultValue(0m);
            e.Property(x => x.CuttingLaborCost).HasPrecision(10, 2).HasDefaultValue(0m);
            e.Property(x => x.TotalCost).HasPrecision(10, 2).HasDefaultValue(0.00m);
            e.Property(x => x.Active).HasDefaultValue(true);
            e.HasOne(x => x.Company)
                .WithMany()
                .HasForeignKey(x => x.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => x.CompanyId).HasDatabaseName("idx_garment_models_company");
            e.HasIndex(x => new { x.CompanyId, x.Code })
                .IsUnique()
                .HasDatabaseName("uniq_garment_models_company_code");
        });

        modelBuilder.Entity<GarmentModelTrim>(e =>
        {
            e.ToTable("garment_model_trims");
            e.Property(x => x.ConsumptionPerUnit).HasPrecision(10, 2);
            e.Property(x => x.Unit).HasMaxLength(50);
            e.HasOne(x => x.GarmentModel)
                .WithMany(x => x.Trims)
                .HasForeignKey(x => x.GarmentModelId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Trim)
                .WithMany(x => x.ModelTrims)
                .HasForeignKey(x => x.TrimId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => x.GarmentModelId).HasDatabaseName("idx_garment_model_trims_model");
        });

        modelBuilder.Entity<Fabric>(e =>
        {
            e.ToTable("fabrics");
            e.Property(x => x.Name).HasMaxLength(255);
            e.Property(x => x.Color).HasMaxLength(100);
            e.Property(x => x.PrintPattern).HasMaxLength(255);
            e.Property(x => x.Price).HasPrecision(10, 2);
            e.Property(x => x.Unit).HasMaxLength(50);
            e.Property(x => x.Active).HasDefaultValue(true);
            e.HasOne(x => x.Company)
                .WithMany()
                .HasForeignKey(x => x.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.ParentFabric)
                .WithMany(x => x.ChildFabrics)
                .HasForeignKey(x => x.ParentFabricId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => x.CompanyId).HasDatabaseName("idx_fabrics_company");
        });

        modelBuilder.Entity<FabricType>(e =>
        {
            e.ToTable("fabric_types");
            e.Property(x => x.Name).HasMaxLength(255);
            e.Property(x => x.Unit).HasMaxLength(50);
            e.Property(x => x.Active).HasDefaultValue(true);
            e.HasOne(x => x.Company)
                .WithMany()
                .HasForeignKey(x => x.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => x.CompanyId).HasDatabaseName("idx_fabric_types_company");
            e.HasIndex(x => new { x.CompanyId, x.Name })
                .IsUnique()
                .HasDatabaseName("uniq_fabric_types_company_name");
        });

        modelBuilder.Entity<FabricVariation>(e =>
        {
            e.ToTable("fabric_variations");
            e.Property(x => x.Color).HasMaxLength(100);
            e.Property(x => x.PrintPattern).HasMaxLength(255);
            e.Property(x => x.Price).HasPrecision(10, 2);
            e.Property(x => x.Active).HasDefaultValue(true);
            e.HasOne(x => x.Company)
                .WithMany()
                .HasForeignKey(x => x.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.FabricType)
                .WithMany(x => x.Variations)
                .HasForeignKey(x => x.FabricTypeId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(x => x.CompanyId).HasDatabaseName("idx_fabric_variations_company");
            e.HasIndex(x => x.FabricTypeId).HasDatabaseName("idx_fabric_variations_type");
            e.HasIndex(x => new
                {
                    x.FabricTypeId,
                    x.Color,
                    x.PrintPattern,
                })
                .IsUnique()
                .HasDatabaseName("uniq_fabric_variations_type_color_print");
        });

        modelBuilder.Entity<GarmentModelFabric>(e =>
        {
            e.ToTable("garment_model_fabrics");
            e.Property(x => x.ConsumptionPerUnit).HasPrecision(10, 2);
            e.Property(x => x.Unit).HasMaxLength(50);
            e.HasOne(x => x.GarmentModel)
                .WithMany(x => x.Fabrics)
                .HasForeignKey(x => x.GarmentModelId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Fabric)
                .WithMany(x => x.ModelFabrics)
                .HasForeignKey(x => x.FabricId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.FabricType)
                .WithMany(x => x.ModelFabrics)
                .HasForeignKey(x => x.FabricTypeId)
                .OnDelete(DeleteBehavior.SetNull);
            e.HasIndex(x => x.GarmentModelId).HasDatabaseName("idx_garment_model_fabrics_model");
            e.HasIndex(x => x.FabricId).HasDatabaseName("idx_garment_model_fabrics_fabric");
            e.HasIndex(x => x.FabricTypeId).HasDatabaseName("idx_garment_model_fabrics_type");
        });

        modelBuilder.Entity<PackagingItem>(e =>
        {
            e.ToTable("packaging_items");
            e.Property(x => x.Name).HasMaxLength(255);
            e.Property(x => x.Unit).HasMaxLength(50);
            e.Property(x => x.CostPrice).HasPrecision(10, 2).HasDefaultValue(0.00m);
            e.Property(x => x.Active).HasDefaultValue(true);
            e.HasOne(x => x.Company)
                .WithMany()
                .HasForeignKey(x => x.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => x.CompanyId).HasDatabaseName("idx_packaging_items_company");
        });

        modelBuilder.Entity<GarmentModelPackaging>(e =>
        {
            e.ToTable("garment_model_packagings");
            e.Property(x => x.ConsumptionPerUnit).HasPrecision(10, 2);
            e.Property(x => x.Unit).HasMaxLength(50);
            e.HasOne(x => x.GarmentModel)
                .WithMany(x => x.PackagingItems)
                .HasForeignKey(x => x.GarmentModelId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.PackagingItem)
                .WithMany(x => x.ModelPackagingItems)
                .HasForeignKey(x => x.PackagingItemId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => x.GarmentModelId).HasDatabaseName("idx_garment_model_packagings_model");
        });
    }
}
