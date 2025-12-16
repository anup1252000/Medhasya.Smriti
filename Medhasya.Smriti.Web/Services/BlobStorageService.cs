using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using System.IO;

namespace Medhasya.Smriti.Web.Services;

/// <summary>
/// Azure Blob Storage service for managing image uploads
/// </summary>
public class BlobStorageService : IBlobStorageService
{
    private readonly BlobServiceClient _blobServiceClient;
    private readonly ILogger<BlobStorageService> _logger;
    private readonly IConfiguration _configuration;
    private readonly string _containerName;

    public BlobStorageService(
        BlobServiceClient blobServiceClient,
        ILogger<BlobStorageService> logger,
        IConfiguration configuration)
    {
        _blobServiceClient = blobServiceClient ?? throw new ArgumentNullException(nameof(blobServiceClient));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        _containerName = _configuration["AzureBlob:ContainerName"] ?? "post-images";
    }

    public async Task<string> UploadImageAsync(Stream imageStream, string fileName, Guid userId)
    {
        try
        {
            _logger.LogInformation("Uploading image {FileName} for user {UserId}", fileName, userId);

            // Get or create the container
            var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
            await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);

            // Generate unique blob name
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            var blobName = $"{userId}/{Guid.NewGuid()}{extension}";

            // Get the blob client
            var blobClient = containerClient.GetBlobClient(blobName);

            // Set content type based on file extension
            var contentType = GetContentType(extension);
            var blobHttpHeaders = new BlobHttpHeaders { ContentType = contentType };

            // Upload the image
            imageStream.Position = 0;
            await blobClient.UploadAsync(imageStream, new BlobUploadOptions
            {
                HttpHeaders = blobHttpHeaders
            });

            var imageUrl = blobClient.Uri.ToString();
            _logger.LogInformation("Image uploaded successfully: {Url}", imageUrl);

            return imageUrl;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading image {FileName} for user {UserId}", fileName, userId);
            throw;
        }
    }

    public async Task DeleteImageAsync(string imageUrl)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
                return;

            _logger.LogInformation("Deleting image: {Url}", imageUrl);

            // Extract blob name from URL
            var uri = new Uri(imageUrl);
            var blobName = uri.LocalPath.TrimStart('/').Replace($"{_containerName}/", "");

            var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
            var blobClient = containerClient.GetBlobClient(blobName);

            await blobClient.DeleteIfExistsAsync();
            _logger.LogInformation("Image deleted successfully: {Url}", imageUrl);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting image: {Url}", imageUrl);
            // Don't throw - image deletion failures shouldn't break the flow
        }
    }

    private static string GetContentType(string extension)
    {
        return extension.ToLowerInvariant() switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".gif" => "image/gif",
            ".webp" => "image/webp",
            ".bmp" => "image/bmp",
            _ => "application/octet-stream"
        };
    }
}
