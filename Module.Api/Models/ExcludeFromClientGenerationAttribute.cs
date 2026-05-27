namespace Module.Api.Models;

/// <summary>
/// Marks API-only models that should not be emitted by client generators.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum)]
public sealed class ExcludeFromClientGenerationAttribute : Attribute
{
}
