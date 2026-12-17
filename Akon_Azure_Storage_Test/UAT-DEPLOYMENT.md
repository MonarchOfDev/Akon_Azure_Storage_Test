# UAT deployment

## Azure identity

The UAT server uses the system-assigned managed identity of the Azure Arc
resource `zajw05dcooadbd1`. It has `Storage Blob Data Contributor` on the
`akon-files-test` container.

The dedicated IIS application pool is `AkonAzureStorageTestUAT`. Its virtual
account must remain a member of the local `Hybrid Agent Extension Applications`
group so it can request tokens from Azure Arc HIMDS.

No Azure client secret, storage account key, or connection string is required.

## Publish

```powershell
dotnet publish /p:PublishProfile=UAT
```

The output is written to `bin\Release\net10.0\publish\UAT` and the generated
`web.config` sets `ASPNETCORE_ENVIRONMENT` to `UAT`.

## IIS

- Use the dedicated `AkonAzureStorageTestUAT` application pool.
- Set .NET CLR Version to **No Managed Code**.
- Disable 32-bit applications.
- Enable Windows Authentication.
- Disable Anonymous Authentication.
- Grant `IIS APPPOOL\AkonAzureStorageTestUAT` read and execute access to the
  deployed application directory.

After deployment or configuration changes, recycle the application pool.
