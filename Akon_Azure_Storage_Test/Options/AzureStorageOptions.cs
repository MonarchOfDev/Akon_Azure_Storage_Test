using System.ComponentModel.DataAnnotations;

namespace Akon_Azure_Storage_Test.Options;

public sealed class AzureStorageOptions
{
    public const string SectionName = "AzureStorage";

    [Required, Url]
    public string ServiceUri { get; init; } = string.Empty;

    [Required]
    [RegularExpression("^[a-z0-9](?:[a-z0-9-]{1,61}[a-z0-9])?$",
        ErrorMessage = "ContainerName must be a valid Azure Blob container name.")]
    public string ContainerName { get; init; } = string.Empty;
}
