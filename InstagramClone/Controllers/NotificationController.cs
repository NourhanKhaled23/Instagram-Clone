using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using InstagramClone.ViewModels;

namespace InstagramClone.Controllers;

[Authorize]
public class NotificationController(
    IUnitOfWork unitOfWork,
    UserManager<ApplicationUser> userManager) : Controller
{
    public async Task<IActionResult> Index()
    {
        var userId = userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        var followingList = await unitOfWork.Follows.FindAsync(f => f.FollowerId == userId);
        var followingIds = followingList.Select(f => f.FollowingId).ToHashSet();

        var followersList = await unitOfWork.Follows.FindAsync(f => f.FollowingId == userId);
        var followerIds = followersList.Select(f => f.FollowerId).ToHashSet();

        var pendingRequestsList = await unitOfWork.FollowRequests.FindAsync(
            fr => fr.ReceiverId == userId,
            ["Sender"]
        );

        var pendingRequests = pendingRequestsList
            .OrderByDescending(fr => fr.CreatedAt)
            .Select(fr => new NotificationFollowRequestItemViewModel
            {
                Id = fr.Id,
                SenderId = fr.SenderId,
                SenderUserName = fr.Sender?.UserName ?? "user",
                SenderFullName = fr.Sender?.FullName,
                SenderProfilePictureUrl = fr.Sender?.ProfilePictureUrl,
                CreatedAtText = GetTimeAgo(fr.CreatedAt)
            })
            .ToList();

        var notificationsList = await unitOfWork.Notifications.FindAsync(
            n => n.UserId == userId,
            new[] { "Actor", "Post" }
        );

        var notifications = notificationsList.OrderByDescending(n => n.CreatedAt).ToList();

        var viewModel = notifications.Select(n => new NotificationItemViewModel
        {
            ActorId = n.ActorId,
            ActorProfilePictureUrl = n.Actor?.ProfilePictureUrl,
            ActorUserName = n.Actor?.UserName ?? "Someone",
            ActorInitial = n.Actor?.UserName?[..1].ToUpper() ?? "U",
            Message = n.Message,
            PostId = n.PostId,
            PostThumbnailUrl = n.Post?.MediaUrl ?? "",
            CreatedAtText = GetTimeAgo(n.CreatedAt),
            IsRead = n.IsRead,
            ShowFollowBack = !string.IsNullOrEmpty(n.ActorId)
                             && n.ActorId != userId
                             && followerIds.Contains(n.ActorId)
                             && !followingIds.Contains(n.ActorId)
        }).ToList();

        // Mark all as read when opening the page
        foreach (var unread in notifications.Where(x => !x.IsRead))
        {
            var trackedNotification = await unitOfWork.Notifications.GetByIdAsync(unread.Id);
            if (trackedNotification != null)
            {
                trackedNotification.IsRead = true;
            }
        }
        await unitOfWork.CompleteAsync();

        return View(new NotificationPageViewModel
        {
            PendingFollowRequests = pendingRequests,
            Notifications = viewModel
        });
    }

    private static string GetTimeAgo(DateTime dateTime)
    {
        var span = DateTime.UtcNow - dateTime;
        if (span.TotalDays > 1) return dateTime.ToString("MMM d");
        if (span.TotalHours > 1) return $"{(int)span.TotalHours}h";
        if (span.TotalMinutes > 1) return $"{(int)span.TotalMinutes}m";
        return "Just now";
    }
}

