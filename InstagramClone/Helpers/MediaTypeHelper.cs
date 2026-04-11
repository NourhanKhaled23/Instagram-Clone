namespace InstagramClone.Helpers;

public static class MediaTypeHelper
{
    private static readonly HashSet<string> ImageExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp"
    };

    private static readonly HashSet<string> VideoExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".mp4"
    };

    public static bool TryGetMediaType(IFormFile file, out MediaType mediaType)
    {
        if (!string.IsNullOrWhiteSpace(file.ContentType))
        {
            if (file.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            {
                mediaType = MediaType.Image;
                return true;
            }

            if (file.ContentType.StartsWith("video/", StringComparison.OrdinalIgnoreCase))
            {
                mediaType = MediaType.Video;
                return true;
            }
        }

        var extension = Path.GetExtension(file.FileName);

        if (ImageExtensions.Contains(extension))
        {
            mediaType = MediaType.Image;
            return true;
        }

        if (VideoExtensions.Contains(extension))
        {
            mediaType = MediaType.Video;
            return true;
        }

        mediaType = default;
        return false;
    }
}