using ConfecApi.Models.Core.Tenants;

namespace ConfecApi.Models.Catalog.Styles;

public class GarmentModelType
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Company Company { get; set; } = null!;
}
