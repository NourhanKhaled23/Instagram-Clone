namespace InstagramClone.Interfaces;

public interface IMediaService
{
    Task<string?> UploadAsync(
        IFormFile file,
        string? folderName = null,
        CancellationToken cancellationToken = default);

    Task<string?> ReplaceAsync(
        IFormFile file,
        string? existingFilePath,
        string? folderName = null,
        CancellationToken cancellationToken = default);

    bool Delete(string filePath);
}