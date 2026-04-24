using System.ComponentModel.DataAnnotations;

namespace InstagramClone.ViewModels.Stories;

public class UpdateStoryViewModel
{
    [MaxLength(200)]
    public string? TextContent { get; set; }
    
    [RegularExpression("^#[0-9A-Fa-f]{6}$")]
    public string? BgColor { get; set; }
    
    [RegularExpression("^#[0-9A-Fa-f]{6}$")]
    public string? TextColor { get; set; }

    [MaxLength(200)]
    public string? CaptionOverlay { get; set; }
}
