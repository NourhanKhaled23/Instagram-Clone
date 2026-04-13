namespace InstagramClone.Services;

public class MediaService(
    IWebHostEnvironment environment,
    IHttpContextAccessor httpContextAccessor) : IMediaService
{
    private const string DefaultFolder = "posts";

    public async Task<string?> UploadAsync(
        IFormFile file,
        string? folderName = null,
        CancellationToken cancellationToken = default)
    {
        if (file == null || file.Length == 0)
            return null;

        folderName ??= DefaultFolder;
        folderName = folderName.ToLower().Trim();

        var uploadsFolder = Path.Combine(
            environment.WebRootPath,
            "uploads",
            folderName);

        if (!Directory.Exists(uploadsFolder))
            Directory.CreateDirectory(uploadsFolder);

        var extension = Path.GetExtension(file.FileName);
        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadsFolder, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
        await file.CopyToAsync(stream, cancellationToken);

        var request = httpContextAccessor.HttpContext?.Request;

        if (request == null)
            return $"/uploads/{folderName}/{fileName}";

        return $"{request.Scheme}://{request.Host}/uploads/{folderName}/{fileName}";
    }

    public async Task<string?> ReplaceAsync(
        IFormFile file,
        string? existingFilePath,
        string? folderName = null,
        CancellationToken cancellationToken = default)
    {
        folderName ??= DefaultFolder;

        var newPath = await UploadAsync(file, folderName, cancellationToken);

        if (!string.IsNullOrWhiteSpace(existingFilePath))
            Delete(existingFilePath);

        return newPath;
    }

    public bool Delete(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            return false;

        var relativePath = Uri.TryCreate(filePath, UriKind.Absolute, out var uri)
            ? uri.AbsolutePath
            : filePath;

        relativePath = relativePath.TrimStart('/');

        var fullPath = Path.Combine(
            environment.WebRootPath,
            relativePath);

        if (!fullPath.Contains("uploads"))
            return false;

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        return true;
    }
}