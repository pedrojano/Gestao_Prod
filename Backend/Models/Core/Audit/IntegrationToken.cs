using ConfecApi.Models.Core.Tenants;

namespace ConfecApi.Models.Core.Integration;

public class IntegrationToken
{
    public int Id { get; set; }
    public int IdCompany { get; set; }
    public Company? Company { get; set; }
    public string Token { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
