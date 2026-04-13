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

        var notificationsList = await unitOfWork.Notifications.FindAsync(
            n => n.UserId == userId,
            new[] { "Actor", "Post" }
        );

        var notifications = notificationsList.OrderByDescending(n => n.CreatedAt).ToList();

        var viewModel = notifications.Select(n => new NotificationItemViewModel
        {
            ActorProfilePictureUrl = n.Actor?.ProfilePictureUrl,
            ActorUserName = n.Actor?.UserName ?? "Someone",
            ActorInitial = n.Actor?.UserName?[..1].ToUpper() ?? "U",
            Message = n.Message,
            PostId = n.PostId,
            PostThumbnailUrl = n.Post?.MediaUrl ?? "",
            CreatedAtText = GetTimeAgo(n.CreatedAt),
            IsRead = n.IsRead
        }).ToList();

        // Mark all as read when opening the page
        foreach (var n in notifications.Where(x => !x.IsRead))
        {
            n.IsRead = true;
        }
        await unitOfWork.CompleteAsync();

        return View(viewModel);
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

