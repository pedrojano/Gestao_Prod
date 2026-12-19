using ConfecApi.Models.Catalog.Suppliers;

namespace ConfecApi.Models.Catalog.Trims;

public class TrimSupplier
{
    public int Id { get; set; }
    public int TrimId { get; set; }
    public int SupplierId { get; set; }
    public decimal UnitPrice { get; set; }
    public string Unit { get; set; } = string.Empty;
    public DateTime EffectiveDate { get; set; } = DateTime.UtcNow;
    public bool Active { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Trim Trim { get; set; } = null!;
    public Supplier Supplier { get; set; } = null!;
}
