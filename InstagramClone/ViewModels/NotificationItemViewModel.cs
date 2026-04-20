namespace InstagramClone.ViewModels;

public class NotificationItemViewModel
{
    public string ActorId { get; set; } = "";
    public string? ActorProfilePictureUrl { get; set; }
    public string ActorUserName { get; set; } = "";
    public string ActorInitial { get; set; } = "";
    public string Message { get; set; } = ""; // liked your post, etc.
    public int? PostId { get; set; }
    public string PostThumbnailUrl { get; set; } = "";
    public string CreatedAtText { get; set; } = "";
    public bool IsRead { get; set; }
    public bool ShowFollowBack { get; set; }
}
