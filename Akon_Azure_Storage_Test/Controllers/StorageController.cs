using Akon_Azure_Storage_Test.Models;
using Akon_Azure_Storage_Test.Services;
using Azure;
using Azure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Akon_Azure_Storage_Test.Controllers;

[Authorize]
public sealed class StorageController(
    IFileStorageService storage,
    ILogger<StorageController> logger) : Controller
{
    private const long MaxUploadBytes = 25 * 1024 * 1024;

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        try
        {
            return View(new StorageIndexViewModel
            {
                Files = await storage.ListAsync(cancellationToken)
            });
        }
        catch (RequestFailedException exception)
        {
            logger.LogError(exception, "Azure Blob Storage could not be listed.");
            return View(new StorageIndexViewModel
            {
                ErrorMessage = "Azure Blob Storage is unavailable. Check the account URI, container, Azure sign-in, and Blob Data Contributor role."
            });
        }
        catch (AuthenticationFailedException exception)
        {
            logger.LogError(exception, "Azure authentication failed while listing Blob Storage.");
            return View(new StorageIndexViewModel
            {
                ErrorMessage = "Azure authentication failed. Sign into Visual Studio with the Azure account that has Blob Data Contributor access, then restart the app."
            });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(MaxUploadBytes)]
    public async Task<IActionResult> Upload(IFormFile? file, CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            TempData["Error"] = "Choose a non-empty file.";
            return RedirectToAction(nameof(Index));
        }

        if (file.Length > MaxUploadBytes)
        {
            TempData["Error"] = "The maximum upload size is 25 MB.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            await using var stream = file.OpenReadStream();
            await storage.UploadAsync(file.FileName, stream, file.ContentType, cancellationToken);
            TempData["Success"] = $"{Path.GetFileName(file.FileName)} was uploaded.";
        }
        catch (RequestFailedException exception) when (exception.Status == StatusCodes.Status409Conflict || exception.Status == StatusCodes.Status412PreconditionFailed)
        {
            TempData["Error"] = "A file with that name already exists.";
        }
        catch (RequestFailedException exception)
        {
            logger.LogError(exception, "Azure Blob Storage upload failed for {FileName}.", Path.GetFileName(file.FileName));
            TempData["Error"] = "The file could not be uploaded to Azure Blob Storage.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Download(string name, CancellationToken cancellationToken)
    {
        try
        {
            var file = await storage.DownloadAsync(name, cancellationToken);
            return file is null
                ? NotFound()
                : File(file.Content, file.ContentType, file.DownloadName);
        }
        catch (RequestFailedException exception)
        {
            logger.LogError(exception, "Azure Blob Storage download failed for {FileName}.", name);
            TempData["Error"] = "The file could not be downloaded.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string name, CancellationToken cancellationToken)
    {
        try
        {
            TempData["Success"] = await storage.DeleteAsync(name, cancellationToken)
                ? $"{Path.GetFileName(name)} was deleted."
                : "The file no longer exists.";
        }
        catch (RequestFailedException exception)
        {
            logger.LogError(exception, "Azure Blob Storage delete failed for {FileName}.", name);
            TempData["Error"] = "The file could not be deleted.";
        }

        return RedirectToAction(nameof(Index));
    }
}
