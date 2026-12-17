using Akon_Azure_Storage_Test.Models;

namespace Akon_Azure_Storage_Test.Services;

public interface IFileStorageService
{
    Task<IReadOnlyList<StoredFile>> ListAsync(CancellationToken cancellationToken);

    Task UploadAsync(
        string fileName,
        Stream content,
        string? contentType,
        CancellationToken cancellationToken);

    Task<StoredFileDownload?> DownloadAsync(
        string fileName,
        CancellationToken cancellationToken);

    Task<bool> DeleteAsync(
        string fileName,
        CancellationToken cancellationToken);
}
