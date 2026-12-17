namespace Akon_Azure_Storage_Test.Models;

public sealed record StoredFileDownload(
    Stream Content,
    string ContentType,
    string DownloadName);
