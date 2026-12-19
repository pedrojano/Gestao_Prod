using ConfecApi.Models.Core.Tenants;

namespace ConfecApi.Models.Catalog.Fabrics;

public class FabricType
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Unit { get; set; }
    public bool Active { get; set; } = true;
    public int? LegacyId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Company Company { get; set; } = null!;
    public ICollection<FabricVariation> Variations { get; set; } = new List<FabricVariation>();
    public ICollection<GarmentModelFabric> ModelFabrics { get; set; } = new List<GarmentModelFabric>();
}