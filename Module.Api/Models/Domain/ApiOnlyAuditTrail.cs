using Module.Api.Models;

namespace YourCompanyName.Product.Api.Models.Domain;

/// <summary>
/// Internal server-side audit model excluded from generated client contracts.
/// </summary>
[ExcludeFromClientGeneration]
public sealed class ApiOnlyAuditTrail
{
    public string CreatedBy { get; set; } = "system";

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
