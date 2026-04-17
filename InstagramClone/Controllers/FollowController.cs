using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using InstagramClone.Hubs;

namespace InstagramClone.Controllers;

[Authorize]
public class FollowController(
    IFollowService followService,
    UserManager<ApplicationUser> userManager,
    IHubContext<NotificationHub> hubContext) : Controller
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleFollow(string userId)
    {
        var currentUserId = userManager.GetUserId(User);
        if (string.IsNullOrEmpty(currentUserId))
            return Unauthorized();

        if (currentUserId == userId)
            return BadRequest(new { message = "You cannot follow yourself." });

        var targetUser = await userManager.FindByIdAsync(userId);
        if (targetUser == null)
            return NotFound(new { message = "User not found." });

        var result = await followService.ToggleFollowAsync(currentUserId, userId);

        // Push real-time notification only on follow
        if (result.IsFollowing && result.NotificationMessage != null)
        {
            await hubContext.Clients.User(userId)
                .SendAsync("NotifyNewNotification", result.NotificationMessage);
        }

        return Json(new
        {
            isFollowing = result.IsFollowing,
            targetFollowerCount = result.TargetFollowerCount,
            targetFollowingCount = result.TargetFollowingCount
        });
    }

    [HttpGet]
    public async Task<IActionResult> GetSuggestions()
    {
        var currentUserId = userManager.GetUserId(User);
        if (currentUserId == null) return Unauthorized();

        var suggestedUsers = await followService.GetSuggestedUsersAsync(currentUserId, 5);
        var vm = suggestedUsers.Select(u => new SuggestedUserViewModel
        {
            UserId = u.Id,
            UserName = u.UserName ?? "user",
            FullName = u.FullName,
            ProfilePictureUrl = u.ProfilePictureUrl
        }).ToList();

        return PartialView("_SuggestedUsersList", vm);
    }
}
