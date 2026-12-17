using Akon_Azure_Storage_Test.Models;
using Akon_Azure_Storage_Test.Options;
using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.Extensions.Options;

namespace Akon_Azure_Storage_Test.Services;

public sealed class AzureBlobStorageService(
    BlobServiceClient blobServiceClient,
    IOptions<AzureStorageOptions> options) : IFileStorageService
{
    private readonly BlobContainerClient _container =
        blobServiceClient.GetBlobContainerClient(options.Value.ContainerName);

    public async Task<IReadOnlyList<StoredFile>> ListAsync(CancellationToken cancellationToken)
    {
        await EnsureContainerAsync(cancellationToken);

        var files = new List<StoredFile>();
        await foreach (var blob in _container.GetBlobsAsync(cancellationToken: cancellationToken))
        {
            files.Add(new StoredFile(
                blob.Name,
                blob.Properties.ContentLength ?? 0,
                blob.Properties.ContentType,
                blob.Properties.LastModified));
        }

        return files
            .OrderByDescending(file => file.LastModified)
            .ToArray();
    }

    public async Task UploadAsync(
        string fileName,
        Stream content,
        string? contentType,
        CancellationToken cancellationToken)
    {
        await EnsureContainerAsync(cancellationToken);

        var blob = _container.GetBlobClient(NormalizeFileName(fileName));
        await blob.UploadAsync(
            content,
            new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders
                {
                    ContentType = string.IsNullOrWhiteSpace(contentType)
                        ? "application/octet-stream"
                        : contentType
                },
                Conditions = new BlobRequestConditions { IfNoneMatch = ETag.All }
            },
            cancellationToken);
    }

    public async Task<StoredFileDownload?> DownloadAsync(
        string fileName,
        CancellationToken cancellationToken)
    {
        var blob = _container.GetBlobClient(NormalizeFileName(fileName));

        try
        {
            var response = await blob.DownloadStreamingAsync(cancellationToken: cancellationToken);
            return new StoredFileDownload(
                response.Value.Content,
                response.Value.Details.ContentType ?? "application/octet-stream",
                Path.GetFileName(fileName));
        }
        catch (RequestFailedException exception) when (exception.Status == StatusCodes.Status404NotFound)
        {
            return null;
        }
    }

    public async Task<bool> DeleteAsync(
        string fileName,
        CancellationToken cancellationToken)
    {
        var blob = _container.GetBlobClient(NormalizeFileName(fileName));
        var response = await blob.DeleteIfExistsAsync(
            DeleteSnapshotsOption.IncludeSnapshots,
            cancellationToken: cancellationToken);

        return response.Value;
    }

    private Task EnsureContainerAsync(CancellationToken cancellationToken) =>
        _container.CreateIfNotExistsAsync(cancellationToken: cancellationToken);

    private static string NormalizeFileName(string fileName)
    {
        var normalized = Path.GetFileName(fileName);
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new ArgumentException("A valid file name is required.", nameof(fileName));
        }

        return normalized;
    }
}
