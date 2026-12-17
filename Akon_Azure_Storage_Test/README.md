# AKON Azure Storage test

This ASP.NET Core MVC prototype uses Windows Authentication for the web user and
`DefaultAzureCredential` for passwordless access to Azure Blob Storage.

## Azure setup

The application expects this default configuration:

- Storage account: `devtestakon`
- Blob service: `https://devtestakon.blob.core.windows.net`
- Container: `akon-files-test`

Create the container and grant the identity running the application the
**Storage Blob Data Contributor** role. For this feasibility test, use your own
City of Johannesburg Azure account by signing in through Visual Studio or by
running `az login`. If the approach is approved for AKON or Genesis, replace the
developer credential with the application identity supplied by the technical
lead and grant that identity the same role on the storage account or container.

Windows Authentication does not automatically delegate the signed-in web
user's identity to Azure. Azure access is made by the application process.

## Configuration

The non-secret settings are in `appsettings.json`. They can be overridden with:

```powershell
$env:AzureStorage__ServiceUri = 'https://devtestakon.blob.core.windows.net'
$env:AzureStorage__ContainerName = 'akon-files-test'
```

No storage account key or connection string is required or stored in the app.

## Run

```powershell
dotnet restore
dotnet run --launch-profile https
```

The sample supports listing, uploading (up to 25 MB), downloading, and deleting
blobs. Uploads do not overwrite an existing blob with the same name.
