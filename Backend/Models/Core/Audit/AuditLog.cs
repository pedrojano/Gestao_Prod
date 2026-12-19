using ConfecApi.Models.Core.Tenants;

namespace ConfecApi.Models.Core.Audit;

public class AuditLog
{
    public int Id { get; set; }
    public int IdCompany { get; set; }
    public Company? Company { get; set; }
    public string Entity { get; set; } = string.Empty;
    public int IdEntity { get; set; }
    public string Camp { get; set; } = string.Empty;
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
    public string User { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
