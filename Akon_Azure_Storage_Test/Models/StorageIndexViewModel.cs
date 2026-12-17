namespace Akon_Azure_Storage_Test.Models;

public sealed class StorageIndexViewModel
{
    public IReadOnlyList<StoredFile> Files { get; init; } = [];
    public string? ErrorMessage { get; init; }
}
