namespace YourCompanyName.Product.Api.Models.Domain;

/// <summary>
/// A model intentionally placed in a long namespace to verify client namespace flattening.
/// </summary>
public sealed class ProductCatalogReference
{
    /// <summary>
    /// Business identifier with an explicit non-default value.
    /// </summary>
    public int ExternalId { get; set; } = 100;

    /// <summary>
    /// Domain label with an explicit non-default value.
    /// </summary>
    public string Label { get; set; } = "standard-domain";
}
