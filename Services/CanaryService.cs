namespace VCanary.Services;

/// <summary>Canary test</summary>
public sealed class CanaryService
{
    public string NormalizeIdentity(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        return value.Trim().ToLowerInvariant();
    }
}