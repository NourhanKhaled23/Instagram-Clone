namespace InstagramClone.Helpers;

public class MaxFileSizeAttribute(long maxFileSize) : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var file = value as IFormFile;

        if (file is not null && file.Length > maxFileSize)
            return new ValidationResult($"Maximum allowed file size is {maxFileSize} bytes.");

        return ValidationResult.Success;
    }
}