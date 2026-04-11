namespace InstagramClone.Interfaces;

public interface IMediaService
{
    Task<string?> UploadAsync(IFormFile file, CancellationToken cancellationToken = default);
    Task<string?> ReplaceAsync(IFormFile file, string? existingFilePath, CancellationToken cancellationToken = default);
    bool Delete(string filePath);
}
