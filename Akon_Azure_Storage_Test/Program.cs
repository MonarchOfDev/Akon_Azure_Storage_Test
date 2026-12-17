using Akon_Azure_Storage_Test.Options;
using Akon_Azure_Storage_Test.Services;
using Azure.Core;
using Azure.Identity;
using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Identity.Web;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services
    .AddAuthentication(OpenIdConnectDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApp(builder.Configuration.GetSection("AzureAd"));

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = options.DefaultPolicy;
});

builder.Services
    .AddOptions<AzureStorageOptions>()
    .Bind(builder.Configuration.GetSection(AzureStorageOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddSingleton(sp =>
{
    var options = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<AzureStorageOptions>>().Value;
    var isDevelopment = sp.GetRequiredService<IHostEnvironment>().IsDevelopment();
    TokenCredential credential;

    if (isDevelopment)
    {
        credential = new DefaultAzureCredential(new DefaultAzureCredentialOptions
        {
            // Local development uses the account signed into Visual Studio.
            ExcludeEnvironmentCredential = true,
            ExcludeWorkloadIdentityCredential = true,
            ExcludeManagedIdentityCredential = true
        });
    }
    else
    {
        // Azure App Service uses its system-assigned managed identity.
        // No storage account key or client secret is stored in the app.
        credential = new ManagedIdentityCredential(ManagedIdentityId.SystemAssigned);
    }

    return new BlobServiceClient(new Uri(options.ServiceUri), credential);
});
builder.Services.AddScoped<IFileStorageService, AzureBlobStorageService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapStaticAssets();

app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Storage}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
