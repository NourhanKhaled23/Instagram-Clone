namespace InstagramClone.Helpers;

public class AllowedExtensionsAttribute(string allowedExtensions) : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var file = value as IFormFile;

        if (file is null)
            return ValidationResult.Success;

        var extension = Path.GetExtension(file.FileName);
        var isAllowed = allowedExtensions
            .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Contains(extension, StringComparer.OrdinalIgnoreCase);

        return !isAllowed
            ? new ValidationResult(
                $"The file type '{extension}' is not allowed. Supported file types are: {allowedExtensions}.")
            : ValidationResult.Success;
    }
}