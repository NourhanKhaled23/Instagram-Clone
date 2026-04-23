using System.ComponentModel.DataAnnotations;

namespace InstagramClone.Models;

public class Story
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    [Required]
    [MaxLength(500)]
    public string MediaUrl { get; set; } = string.Empty;

    [MaxLength(50)]
    public string StoryType { get; set; } = "image"; // image or text

    public string? TextContent { get; set; }
    
    [MaxLength(7)]
    public string? BgColor { get; set; } 
    
    [MaxLength(7)]
    public string? TextColor { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAt { get; set; } = DateTime.UtcNow.AddHours(24);
    public DateTime? UpdatedAt { get; set; }

    public bool IsEdited { get; set; } = false;
    public bool IsDeleted { get; set; } = false;

    public ICollection<StoryView> Views { get; set; } = new List<StoryView>();
    public ICollection<StoryReaction> Reactions { get; set; } = new List<StoryReaction>();
}

public class StoryView
{
    public int Id { get; set; }
    public int StoryId { get; set; }
    public Story Story { get; set; } = null!;

    public string ViewerId { get; set; } = string.Empty;
    public ApplicationUser Viewer { get; set; } = null!;

    public DateTime ViewedAt { get; set; } = DateTime.UtcNow;
}

public class StoryReaction
{
    public int Id { get; set; }
    public int StoryId { get; set; }
    public Story Story { get; set; } = null!;

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    [Required]
    [MaxLength(10)]
    public string Emoji { get; set; } = string.Empty;

    public DateTime ReactedAt { get; set; } = DateTime.UtcNow;
}
