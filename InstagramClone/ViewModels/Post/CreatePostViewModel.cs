namespace InstagramClone.ViewModels.Post;

public class CreatePostViewModel
{
    public const long MaxMediaFileSizeBytes = FileSettings.MaxFileSizeInBytes;

    [StringLength(2200)] public string? Caption { get; set; }

    [Required(ErrorMessage = "Please upload one media file.")]
    [AllowedExtensions(FileSettings.AllowedExtensions)]
    [MaxFileSize(FileSettings.MaxFileSizeInBytes)]
    public IFormFile? MediaFile { get; set; }
}