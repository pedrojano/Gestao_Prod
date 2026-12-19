using ConfecApi.Models.Catalog.Fabrics;
using ConfecApi.Models.Catalog.Packaging;
using ConfecApi.Models.Core.Tenants;

namespace ConfecApi.Models.Catalog.Styles;

public class GarmentModel
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public int StockThreshold { get; set; } = 50;
    public decimal? SewingLaborCost { get; set; } = 0m;
    public decimal? CuttingLaborCost { get; set; } = 0m;
    public decimal TotalCost { get; set; }
    public bool Active { get; set; } = true;
    public string? ImageUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Company Company { get; set; } = null!;
    public ICollection<GarmentModelTrim> Trims { get; set; } = new List<GarmentModelTrim>();
    public ICollection<GarmentModelFabric> Fabrics { get; set; } = new List<GarmentModelFabric>();
    public ICollection<GarmentModelPackaging> PackagingItems { get; set; } =
        new List<GarmentModelPackaging>();
}
