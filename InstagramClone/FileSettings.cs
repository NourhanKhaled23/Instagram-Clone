namespace InstagramClone;

public static class FileSettings
{
    public const string AllowedExtensions = ".jpg,.jpeg,.png,.webp,.mp4";
    public const long MaxFileSizeInBytes = 25L * 1024 * 1024;
    public const long MaxFileSizeInMB = MaxFileSizeInBytes / (1024 * 1024);
}
