using ConfecApi.Models.Core.Tenants;

namespace ConfecApi.Models.Catalog.Fabrics;

public class Fabric
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int? ParentFabricId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string? PrintPattern { get; set; }
    public decimal? Price { get; set; }
    public string? Unit { get; set; }
    public string? Description { get; set; }
    public bool Active { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Company Company { get; set; } = null!;
    public Fabric? ParentFabric { get; set; }
    public ICollection<Fabric> ChildFabrics { get; set; } = new List<Fabric>();
    public ICollection<GarmentModelFabric> ModelFabrics { get; set; } = new List<GarmentModelFabric>();
}