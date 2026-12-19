using ConfecApi.Models.Core.Tenants;

namespace ConfecApi.Models.Catalog.Trims;

public class Trim
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal CostPrice { get; set; }
    public bool Active { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public Company Company { get; set; } = null!;

    public ICollection<TrimSupplier> Suppliers {get; set;} = new List<TrimSupplier>();
    public ICollection<Styles.GarmentModelTrim> ModelTrims { get; set; } = new List<Styles.GarmentModelTrim>();

}
