namespace InstagramClone.ViewModels;

public class NotificationPageViewModel
{
    public List<NotificationFollowRequestItemViewModel> PendingFollowRequests { get; set; } = [];
    public List<NotificationItemViewModel> Notifications { get; set; } = [];
}

public class NotificationFollowRequestItemViewModel
{
    public int Id { get; set; }
    public string SenderId { get; set; } = string.Empty;
    public string SenderUserName { get; set; } = string.Empty;
    public string? SenderFullName { get; set; }
    public string? SenderProfilePictureUrl { get; set; }
    public string CreatedAtText { get; set; } = string.Empty;
}
