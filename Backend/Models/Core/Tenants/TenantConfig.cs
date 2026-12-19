namespace ConfecApi.Models.Core.Tenants;

public class TenantConfig
{
    public int Id { get; set; }
    public int IdCompany { get; set; }
    public Company? Company { get; set; }
    public string? WhatsappNumber { get; set; }
    public string? WhatsappToken { get; set; }
    public string? WhatsappType { get; set; }
    public bool Active { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}