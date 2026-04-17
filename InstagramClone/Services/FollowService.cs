using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Linq;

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
        // Check if there's any block between these users
        var isBlocked = await _unitOfWork.Blocks.AnyAsync(b => 
            (b.BlockerId == currentUserId && b.BlockedId == targetUserId) || 
            (b.BlockerId == targetUserId && b.BlockedId == currentUserId));

        if (isBlocked)
        {
            return new FollowResult
            {
                Success = false,
                ErrorMessage = "You cannot follow this user due to a block relationship."
            };
        }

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

    public async Task<List<ApplicationUser>> GetSuggestedUsersAsync(string? userId, int count)
    {
        if (string.IsNullOrEmpty(userId))
        {
            return await _userManager.Users
                .OrderBy(u => Guid.NewGuid())
                .Take(count)
                .ToListAsync();
        }

        // 1. Get people the user already follows
        var following = await _unitOfWork.Follows.FindAsync(f => f.FollowerId == userId);
        var followingIds = following.Select(f => f.FollowingId).ToList();

        // 2. Get people who have blocked the user or are blocked by the user
        var blocks = await _unitOfWork.Blocks.FindAsync(b => b.BlockerId == userId || b.BlockedId == userId);
        var blockedIds = blocks.Select(b => b.BlockerId == userId ? b.BlockedId : b.BlockerId).ToList();

        // ids to exclude: self, following, blocked
        var excludeIds = followingIds.Concat(blockedIds).Append(userId).Distinct().ToList();

        // 3. Simple algorithm: People followed by people you follow
        var friendsOfFriendsFollows = await _unitOfWork.Follows.FindAsync(
            f => followingIds.Contains(f.FollowerId) && !excludeIds.Contains(f.FollowingId),
            ["Following"]);
            
        var friendsOfFriends = friendsOfFriendsFollows
            .Select(f => f.Following)
            .DistinctBy(u => u.Id)
            .Take(count)
            .ToList();

        if (friendsOfFriends.Count < count)
        {
            // 4. Fallback: Random users not in exclude list
            var currentFriendsOfFriendsIds = friendsOfFriends.Select(f => f.Id).ToList();
            var moreSuggestions = await _userManager.Users
                .Where(u => !excludeIds.Contains(u.Id) && !currentFriendsOfFriendsIds.Contains(u.Id))
                .OrderBy(u => Guid.NewGuid()) 
                .Take(count - friendsOfFriends.Count)
                .ToListAsync();

            friendsOfFriends.AddRange(moreSuggestions);
        }

        return friendsOfFriends.Take(count).ToList();
    }
}
