using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace InstagramClone.ViewModels.Stories;

public class CreateStoryViewModel
{
    [Required]
    public string StoryType { get; set; } = "image";

    public IFormFile? Image { get; set; }
    
    [MaxLength(200)]
    public string? CaptionOverlay { get; set; }

    [MaxLength(200)]
    public string? TextContent { get; set; }
    
    [RegularExpression("^#[0-9A-Fa-f]{6}$")]
    public string? BgColor { get; set; } = "#000000";
    
    [RegularExpression("^#[0-9A-Fa-f]{6}$")]
    public string? TextColor { get; set; } = "#FFFFFF";
}
