using ConfecApi.Models.Core.Tenants;

namespace ConfecApi.Models.Catalog.Packaging;

public class PackagingItem
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal CostPrice { get; set; }
    public bool Active { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Company Company { get; set; } = null!;
    public ICollection<GarmentModelPackaging> ModelPackagingItems { get; set; } = new List<GarmentModelPackaging>();
}