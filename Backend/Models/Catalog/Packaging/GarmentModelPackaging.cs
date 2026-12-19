using ConfecApi.Models.Catalog.Styles;

namespace ConfecApi.Models.Catalog.Packaging;

public class GarmentModelPackaging
{
    public int Id { get; set; }
    public int GarmentModelId { get; set; }
    public int PackagingItemId { get; set; }
    public decimal ConsumptionPerUnit { get; set; }
    public string Unit { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public GarmentModel GarmentModel { get; set; } = null!;
    public PackagingItem PackagingItem { get; set; } = null!;
}