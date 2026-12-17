namespace Akon_Azure_Storage_Test.Models;

public sealed record StoredFile(
    string Name,
    long Size,
    string? ContentType,
    DateTimeOffset? LastModified);
