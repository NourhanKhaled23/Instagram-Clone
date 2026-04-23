using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using InstagramClone.Hubs;

namespace InstagramClone.Controllers;

[Authorize(Roles = "User")]
public class FollowController(
    IFollowService followService,
    UserManager<ApplicationUser> userManager,
    IHubContext<NotificationHub> hubContext) : Controller
{
    // ==================== Direct Follow/Unfollow ====================

    /// <summary>
    /// Follow a user. For public accounts, creates Follow immediately.
    /// For private accounts, creates FollowRequest (Pending).
    /// </summary>
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Follow(string userId)
    {
        var currentUserId = userManager.GetUserId(User);
        if (string.IsNullOrEmpty(currentUserId))
            return Unauthorized();

        if (currentUserId == userId)
            return BadRequest(new { success = false, message = "You cannot follow yourself." });

        var targetUser = await userManager.FindByIdAsync(userId);
        if (targetUser == null)
            return NotFound(new { success = false, message = "User not found." });

        var result = await followService.FollowAsync(currentUserId, userId);

        if (!result.Success)
            return BadRequest(new { success = false, message = result.ErrorMessage });

        // Push real-time notification
        if (result.Message != null)
        {
            await hubContext.Clients.User(userId)
                .SendAsync("NotifyNewNotification", result.Message);
        }

        return Ok(new
        {
            success = true,
            message = result.Message,
            followerCount = result.FollowerCount,
            followingCount = result.FollowingCount
        });
    }

    /// <summary>
    /// Unfollow a user. Removes Follow record and any pending FollowRequest.
    /// </summary>
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Unfollow(string userId)
    {
        var currentUserId = userManager.GetUserId(User);
        if (string.IsNullOrEmpty(currentUserId))
            return Unauthorized();

        if (currentUserId == userId)
            return BadRequest(new { success = false, message = "You cannot unfollow yourself." });

        var targetUser = await userManager.FindByIdAsync(userId);
        if (targetUser == null)
            return NotFound(new { success = false, message = "User not found." });

        var result = await followService.UnfollowAsync(currentUserId, userId);

        if (!result.Success)
            return BadRequest(new { success = false, message = result.ErrorMessage });

        return Ok(new
        {
            success = true,
            message = result.Message,
            followerCount = result.FollowerCount,
            followingCount = result.FollowingCount
        });
    }

    // ==================== Follow Requests ====================

    /// <summary>
    /// Send a follow request to a private account.
    /// </summary>
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SendFollowRequest(string userId)
    {
        var currentUserId = userManager.GetUserId(User);
        if (string.IsNullOrEmpty(currentUserId))
            return Unauthorized();

        if (currentUserId == userId)
            return BadRequest(new { success = false, message = "You cannot send a request to yourself." });

        var targetUser = await userManager.FindByIdAsync(userId);
        if (targetUser == null)
            return NotFound(new { success = false, message = "User not found." });

        var result = await followService.SendFollowRequestAsync(currentUserId, userId);

        if (!result.Success)
            return BadRequest(new { success = false, message = result.ErrorMessage });

        // Push real-time notification
        var currentUser = await userManager.FindByIdAsync(currentUserId);
        var notificationMsg = $"{currentUser?.FullName ?? currentUser?.UserName ?? "Someone"} wants to follow you.";
        await hubContext.Clients.User(userId)
            .SendAsync("NotifyNewNotification", notificationMsg);

        return Ok(new
        {
            success = true,
            message = result.Message,
            followRequestId = result.FollowRequestId,
            pendingRequestCount = result.PendingRequestCount
        });
    }

    /// <summary>
    /// Accept a pending follow request.
    /// </summary>
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AcceptFollowRequest(int followRequestId)
    {
        var currentUserId = userManager.GetUserId(User);
        if (string.IsNullOrEmpty(currentUserId))
            return Unauthorized();

        var result = await followService.AcceptFollowRequestAsync(currentUserId, followRequestId);

        if (!result.Success)
            return BadRequest(new { success = false, message = result.ErrorMessage });

        // Push real-time notification to the requester
        var currentUser = await userManager.FindByIdAsync(currentUserId);
        var notificationMsg = $"{currentUser?.FullName ?? currentUser?.UserName ?? "Someone"} accepted your follow request.";
        // Note: We'd need the senderId to send this, but we don't have it. This will be handled in service layer.

        return Ok(new
        {
            success = true,
            message = result.Message,
            pendingRequestCount = result.PendingRequestCount
        });
    }

    /// <summary>
    /// Reject a pending follow request.
    /// </summary>
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RejectFollowRequest(int followRequestId)
    {
        var currentUserId = userManager.GetUserId(User);
        if (string.IsNullOrEmpty(currentUserId))
            return Unauthorized();

        var result = await followService.RejectFollowRequestAsync(currentUserId, followRequestId);

        if (!result.Success)
            return BadRequest(new { success = false, message = result.ErrorMessage });

        return Ok(new
        {
            success = true,
            message = result.Message,
            pendingRequestCount = result.PendingRequestCount
        });
    }

    /// <summary>
    /// View pending follow requests for the current user.
    /// </summary>
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> PendingRequests()
    {
        var currentUserId = userManager.GetUserId(User);
        if (string.IsNullOrEmpty(currentUserId))
            return Unauthorized();

        var pendingRequests = await followService.GetPendingRequestsAsync(currentUserId);

        return View(pendingRequests);
    }

    // ==================== Query/Status Methods ====================

    /// <summary>
    /// Get the follow status between the current user and a target user.
    /// Returns JSON with follow/block/request status.
    /// </summary>
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetFollowStatus(string userId)
    {
        var currentUserId = userManager.GetUserId(User);

        if (string.IsNullOrEmpty(userId))
            return BadRequest(new { success = false, message = "User ID required." });

        var targetUser = await userManager.FindByIdAsync(userId);
        if (targetUser == null)
            return NotFound(new { success = false, message = "User not found." });

        // Anonymous users see public info only
        if (string.IsNullOrEmpty(currentUserId))
        {
            return Ok(new
            {
                success = true,
                isFollowing = false,
                hasPendingRequest = false,
                isFollowedBy = false,
                isBlocked = false,
                followerCount = await followService.GetFollowerCountAsync(userId),
                followingCount = await followService.GetFollowingCountAsync(userId),
                isAnonymous = true
            });
        }

        if (currentUserId == userId)
            return BadRequest(new { success = false, message = "Cannot get status for yourself." });

        var status = await followService.GetFollowStatusAsync(currentUserId, userId);

        return Ok(new
        {
            success = true,
            isFollowing = status.IsFollowing,
            hasPendingRequest = status.HasPendingRequest,
            isFollowedBy = status.IsFollowedBy,
            isBlocked = status.IsBlocked,
            followerCount = status.FollowerCount,
            followingCount = status.FollowingCount,
            isAnonymous = false
        });
    }

    /// <summary>
    /// Get suggested users to follow.
    /// </summary>
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetSuggestions()
    {
        var currentUserId = userManager.GetUserId(User);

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

    // ==================== Legacy Methods (Backward Compatibility) ====================

    /// <summary>
    /// Legacy method for backward compatibility. DO NOT use in new code.
    /// Use Follow and Unfollow instead.
    /// </summary>
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Obsolete("Use Follow or Unfollow instead")]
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

        if (!result.Success)
            return BadRequest(new { message = result.ErrorMessage });

        // Push real-time notification only on follow
        if (result.IsFollowing && result.Message != null)
        {
            await hubContext.Clients.User(userId)
                .SendAsync("NotifyNewNotification", result.Message);
        }

        return Json(new
        {
            isFollowing = result.IsFollowing,
            targetFollowerCount = result.FollowerCount,
            targetFollowingCount = result.FollowingCount
        });
    }
}

