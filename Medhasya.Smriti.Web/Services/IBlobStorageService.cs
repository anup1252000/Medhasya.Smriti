using System.IO;

namespace Medhasya.Smriti.Web.Services;

/// <summary>
/// Interface for Azure Blob Storage operations
/// </summary>
public interface IBlobStorageService
{
    /// <summary>
    /// Uploads an image to Azure Blob Storage
    /// </summary>
    /// <param name="imageStream">The image stream to upload</param>
    /// <param name="fileName">The original file name</param>
    /// <param name="userId">The user ID uploading the image</param>
    /// <returns>The URL of the uploaded image</returns>
    Task<string> UploadImageAsync(Stream imageStream, string fileName, Guid userId);

    /// <summary>
    /// Deletes an image from Azure Blob Storage
    /// </summary>
    /// <param name="imageUrl">The URL of the image to delete</param>
    Task DeleteImageAsync(string imageUrl);
}
