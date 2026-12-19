using ConfecApi.Models.Catalog.Styles;

namespace ConfecApi.Models.Catalog.Fabrics;

public class GarmentModelFabric
{
    public int Id { get; set; }
    public int GarmentModelId { get; set; }
    public int FabricId { get; set; }
    public int? FabricTypeId { get; set; }
    public decimal ConsumptionPerUnit { get; set; }
    public string Unit { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public GarmentModel GarmentModel { get; set; } = null!;
    public Fabric Fabric { get; set; } = null!;
    public FabricType? FabricType { get; set; }
}