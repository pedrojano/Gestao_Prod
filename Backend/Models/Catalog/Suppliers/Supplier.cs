using ConfecApi.Models.Catalog.Trims;
using ConfecApi.Models.Core.Tenants;

namespace ConfecApi.Models.Catalog.Suppliers;

public class Supplier
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? WhatsappNumber { get; set; }
    public bool Active { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public Company Company { get; set; } = null!;
    public ICollection<TrimSupplier> TrimSuppliers { get; set; } = new List<TrimSupplier>();
}