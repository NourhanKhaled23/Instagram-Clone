namespace InstagramClone.ViewModels;

public class NotificationPageViewModel
{
    public List<NotificationFollowRequestItemViewModel> PendingFollowRequests { get; set; } = [];
    public List<NotificationItemViewModel> Notifications { get; set; } = [];
}
