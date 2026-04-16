using Microsoft.AspNetCore.Identity;

namespace InstagramClone.Services;

public class FollowService : IFollowService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly UserManager<ApplicationUser> _userManager;

    public FollowService(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
    {
        _unitOfWork = unitOfWork;
        _userManager = userManager;
    }

    public async Task<FollowResult> ToggleFollowAsync(string currentUserId, string targetUserId)
    {
        var existingFollow = await _unitOfWork.Follows
            .FirstOrDefaultAsync(f => f.FollowerId == currentUserId && f.FollowingId == targetUserId);

        string? notificationMessage = null;

        if (existingFollow != null)
        {
            // Unfollow
            _unitOfWork.Follows.Remove(existingFollow);
        }
        else
        {
            // Follow
            await _unitOfWork.Follows.AddAsync(new Follow
            {
                FollowerId = currentUserId,
                FollowingId = targetUserId,
                CreatedAt = DateTime.UtcNow
            });

            // Build notification message
            var currentUser = await _userManager.FindByIdAsync(currentUserId);
            notificationMessage = $"{currentUser?.FullName ?? currentUser?.UserName ?? "Someone"} started following you.";

            await _unitOfWork.Notifications.AddAsync(new Notification
            {
                UserId = targetUserId,
                ActorId = currentUserId,
                Message = notificationMessage,
                CreatedAt = DateTime.UtcNow,
                IsRead = false
            });
        }

        await _unitOfWork.CompleteAsync();

        return new FollowResult
        {
            IsFollowing = existingFollow == null,
            TargetFollowerCount = await GetFollowerCountAsync(targetUserId),
            TargetFollowingCount = await GetFollowingCountAsync(targetUserId),
            NotificationMessage = notificationMessage
        };
    }

    public async Task<bool> IsFollowingAsync(string followerId, string followingId)
    {
        var follow = await _unitOfWork.Follows
            .FirstOrDefaultAsync(f => f.FollowerId == followerId && f.FollowingId == followingId);
        return follow != null;
    }

    public async Task<int> GetFollowerCountAsync(string userId)
    {
        return await _unitOfWork.Follows.CountAsync(f => f.FollowingId == userId);
    }

    public async Task<int> GetFollowingCountAsync(string userId)
    {
        return await _unitOfWork.Follows.CountAsync(f => f.FollowerId == userId);
    }
}
