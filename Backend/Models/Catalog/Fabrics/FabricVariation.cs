using ConfecApi.Models.Core.Tenants;

namespace ConfecApi.Models.Catalog.Fabrics;

public class FabricVariation
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int FabricTypeId { get; set; }
    public string Color { get; set; } = string.Empty;
    public string? PrintPattern { get; set; }
    public decimal? Price { get; set; }
    public bool Active { get; set; } = true;
    public int? LegacyId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Company Company { get; set; } = null!;
    public FabricType FabricType { get; set; } = null!;
}