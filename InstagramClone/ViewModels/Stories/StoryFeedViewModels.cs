namespace InstagramClone.ViewModels.Stories;

public class StoryUserViewModel
{
    public string UserId { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public List<StoryItemViewModel> Stories { get; set; } = new();
}

public class StoryItemViewModel
{
    public int StoryId { get; set; }
    public string MediaUrl { get; set; } = string.Empty;
    public string StoryType { get; set; } = "image";
    public string? TextContent { get; set; }
    public string? BgColor { get; set; }
    public string? TextColor { get; set; }
    public string TimeLeft { get; set; } = string.Empty;
    public string TimeAgo { get; set; } = string.Empty;
    public bool HasSeen { get; set; }
    public bool IsEdited { get; set; }
    
    // Insights (only populated for owner)
    public int ViewCount { get; set; }
    public List<ViewerItemViewModel> Viewers { get; set; } = new();
    public List<ReactionGroupItem> Reactions { get; set; } = new();
}

public class ViewerItemViewModel
{
    public string UserId { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public DateTime ViewedAt { get; set; }
}

public class ReactionGroupItem
{
    public string Emoji { get; set; } = string.Empty;
    public int Count { get; set; }
}
