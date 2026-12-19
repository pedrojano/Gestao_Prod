namespace ConfecApi.Models.Core.Tenants;

public class Company
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Cnpj { get; set; }
    public string Plan { get; set; } = "basico";
    public DateTime? PlanExpirationDate { get; set; }
    public int UserLimit { get; set; } = 3;
    public bool Active { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}