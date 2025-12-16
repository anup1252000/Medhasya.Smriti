using System.IO;

namespace Medhasya.Smriti.Web.Services;

/// <summary>
/// Local file-based storage service for development when Azure Blob Storage is not configured
/// Stores images in wwwroot/uploads folder
/// </summary>
public class LocalBlobStorageService : IBlobStorageService
{
    private readonly ILogger<LocalBlobStorageService> _logger;
    private readonly IWebHostEnvironment _environment;
    private readonly string _uploadsFolder;

    public LocalBlobStorageService(
        ILogger<LocalBlobStorageService> logger,
        IWebHostEnvironment environment)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _environment = environment ?? throw new ArgumentNullException(nameof(environment));
        _uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "images");
        
        // Ensure uploads directory exists
        if (!Directory.Exists(_uploadsFolder))
        {
            Directory.CreateDirectory(_uploadsFolder);
        }
    }

    public async Task<string> UploadImageAsync(Stream imageStream, string fileName, Guid userId)
    {
        try
        {
            _logger.LogInformation("=== LOCAL BLOB STORAGE: Starting image upload ===");
            _logger.LogInformation("FileName: {FileName}, UserId: {UserId}", fileName, userId);
            _logger.LogInformation("WebRootPath: {WebRootPath}", _environment.WebRootPath);
            _logger.LogInformation("UploadsFolder: {UploadsFolder}", _uploadsFolder);

            // Ensure base uploads folder exists
            if (!Directory.Exists(_uploadsFolder))
            {
                Directory.CreateDirectory(_uploadsFolder);
                _logger.LogInformation("Created uploads folder: {UploadsFolder}", _uploadsFolder);
            }

            // Create user-specific folder
            var userFolder = Path.Combine(_uploadsFolder, userId.ToString());
            if (!Directory.Exists(userFolder))
            {
                Directory.CreateDirectory(userFolder);
                _logger.LogInformation("Created user folder: {UserFolder}", userFolder);
            }

            // Generate unique file name
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            var uniqueFileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(userFolder, uniqueFileName);

            _logger.LogInformation("Saving file to: {FilePath}", filePath);
            _logger.LogInformation("Image stream length: {Length} bytes", imageStream.Length);

            // Save the file
            imageStream.Position = 0;
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await imageStream.CopyToAsync(fileStream);
            }

            // Verify file was created
            if (File.Exists(filePath))
            {
                var fileInfo = new FileInfo(filePath);
                _logger.LogInformation("File saved successfully. Size: {Size} bytes", fileInfo.Length);
            }
            else
            {
                _logger.LogError("File was NOT created at: {FilePath}", filePath);
            }

            // Return relative URL
            var relativeUrl = $"/uploads/images/{userId}/{uniqueFileName}";
            _logger.LogInformation("=== LOCAL BLOB STORAGE: Image uploaded successfully ===");
            _logger.LogInformation("Relative URL: {Url}", relativeUrl);

            return relativeUrl;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading image locally: {FileName} for user {UserId}", fileName, userId);
            throw;
        }
    }

    public Task DeleteImageAsync(string imageUrl)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(imageUrl) || !imageUrl.StartsWith("/uploads/"))
                return Task.CompletedTask;

            _logger.LogInformation("Deleting local image: {Url}", imageUrl);

            // Convert URL to file path
            var relativePath = imageUrl.TrimStart('/');
            var filePath = Path.Combine(_environment.WebRootPath, relativePath);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                _logger.LogInformation("Local image deleted: {Path}", filePath);
            }

            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting local image: {Url}", imageUrl);
            return Task.CompletedTask;
        }
    }
}
