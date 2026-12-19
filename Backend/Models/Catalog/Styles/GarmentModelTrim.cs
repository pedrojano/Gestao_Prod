using ConfecApi.Models.Catalog.Trims;

namespace ConfecApi.Models.Catalog.Styles;

public class GarmentModelTrim
{
    public int Id { get; set; }
    public int GarmentModelId { get; set; }
    public int TrimId { get; set; }
    public decimal ConsumptionPerUnit { get; set; }
    public string Unit { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public GarmentModel GarmentModel { get; set; } = null!;
    public Trim Trim { get; set; } = null!;
}
