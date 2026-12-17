namespace Akon_Azure_Storage_Test.Models;

public sealed class IdentityDiagnosticsViewModel
{
    public string? DisplayName { get; init; }
    public string? PreferredUsername { get; init; }
    public string? Email { get; init; }
    public string? SapNumberCandidate { get; init; }
    public string? EmailCandidate { get; init; }
    public string? EntraObjectId { get; init; }
    public string? EntraTenantId { get; init; }
    public IReadOnlyList<IdentityClaimValue> Claims { get; init; } = [];
}

public sealed record IdentityClaimValue(string Type, string Value);
