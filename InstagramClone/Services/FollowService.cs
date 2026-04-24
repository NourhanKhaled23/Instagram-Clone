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

    // ==================== Follow/Unfollow ====================

    public async Task<FollowResult> FollowAsync(string currentUserId, string targetUserId)
    {
        // Validation
        if (currentUserId == targetUserId)
            return new FollowResult { Success = false, ErrorMessage = "You cannot follow yourself." };

        var targetUser = await _userManager.FindByIdAsync(targetUserId);
        if (targetUser == null)
            return new FollowResult { Success = false, ErrorMessage = "User not found." };

        // Check block relationship
        if (await IsBlockedAsync(currentUserId, targetUserId))
            return new FollowResult { Success = false, ErrorMessage = "You cannot follow this user due to a block relationship." };

        // Check if already following
        if (await IsFollowingAsync(currentUserId, targetUserId))
            return new FollowResult { Success = false, ErrorMessage = "You are already following this user." };

        // Check if pending request exists
        if (await HasPendingRequestAsync(currentUserId, targetUserId))
            return new FollowResult { Success = false, ErrorMessage = "A follow request is already pending." };

        string message;

        if (targetUser.IsPrivate)
        {
            // Private account: Create FollowRequest
            var followRequest = new FollowRequest
            {
                SenderId = currentUserId,
                ReceiverId = targetUserId,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.FollowRequests.AddAsync(followRequest);
            message = "Follow request sent.";

            // Create notification
            var currentUser = await _userManager.FindByIdAsync(currentUserId);
            var notificationMsg = $"{currentUser?.FullName ?? currentUser?.UserName ?? "Someone"} wants to follow you.";
            await _unitOfWork.Notifications.AddAsync(new Notification
            {
                UserId = targetUserId,
                ActorId = currentUserId,
                Message = notificationMsg,
                CreatedAt = DateTime.UtcNow,
                IsRead = false
            });
        }
        else
        {
            // Public account: Create Follow directly
            var follow = new Follow
            {
                FollowerId = currentUserId,
                FollowingId = targetUserId,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Follows.AddAsync(follow);
            message = "Now following.";

            // Create notification
            var currentUser = await _userManager.FindByIdAsync(currentUserId);
            var notificationMsg = $"{currentUser?.FullName ?? currentUser?.UserName ?? "Someone"} started following you.";
            await _unitOfWork.Notifications.AddAsync(new Notification
            {
                UserId = targetUserId,
                ActorId = currentUserId,
                Message = notificationMsg,
                CreatedAt = DateTime.UtcNow,
                IsRead = false
            });
        }

        await _unitOfWork.CompleteAsync();

        return new FollowResult
        {
            Success = true,
            Message = message,
            FollowerCount = await GetFollowerCountAsync(targetUserId),
            FollowingCount = await GetFollowingCountAsync(targetUserId)
        };
    }

    public async Task<FollowResult> UnfollowAsync(string currentUserId, string targetUserId)
    {
        // Validation
        if (currentUserId == targetUserId)
            return new FollowResult { Success = false, ErrorMessage = "You cannot unfollow yourself." };

        var targetUser = await _userManager.FindByIdAsync(targetUserId);
        if (targetUser == null)
            return new FollowResult { Success = false, ErrorMessage = "User not found." };

        // Remove Follow record if exists
        var follow = await _unitOfWork.Follows
            .FirstOrDefaultAsync(f => f.FollowerId == currentUserId && f.FollowingId == targetUserId);

        if (follow != null)
            _unitOfWork.Follows.Remove(follow);

        // Remove any pending FollowRequest if exists
        var pendingRequest = await _unitOfWork.FollowRequests
            .FirstOrDefaultAsync(fr => fr.SenderId == currentUserId && fr.ReceiverId == targetUserId);

        if (pendingRequest != null)
            _unitOfWork.FollowRequests.Remove(pendingRequest);

        // Must have removed something
        if (follow == null && pendingRequest == null)
            return new FollowResult { Success = false, ErrorMessage = "You are not following this user." };

        var currentUser = await _userManager.FindByIdAsync(currentUserId);

        if (follow != null)
        {
            await _unitOfWork.Notifications.AddAsync(new Notification
            {
                UserId = targetUserId,
                ActorId = currentUserId,
                Message = $"{currentUser?.FullName ?? currentUser?.UserName ?? "Someone"} stopped following you.",
                CreatedAt = DateTime.UtcNow,
                IsRead = false
            });
        }

        if (pendingRequest != null)
        {
            await _unitOfWork.Notifications.AddAsync(new Notification
            {
                UserId = targetUserId,
                ActorId = currentUserId,
                Message = $"{currentUser?.FullName ?? currentUser?.UserName ?? "Someone"} canceled the follow request.",
                CreatedAt = DateTime.UtcNow,
                IsRead = false
            });
        }

        await _unitOfWork.CompleteAsync();

        return new FollowResult
        {
            Success = true,
            Message = "Unfollowed.",
            FollowerCount = await GetFollowerCountAsync(targetUserId),
            FollowingCount = await GetFollowingCountAsync(targetUserId)
        };
    }

    // ==================== Follow Requests ====================

    public async Task<FollowRequestResult> SendFollowRequestAsync(string senderId, string receiverId)
    {
        // Validation
        if (senderId == receiverId)
            return new FollowRequestResult { Success = false, ErrorMessage = "You cannot send a request to yourself." };

        var receiver = await _userManager.FindByIdAsync(receiverId);
        if (receiver == null)
            return new FollowRequestResult { Success = false, ErrorMessage = "User not found." };

        // Only for private accounts
        if (!receiver.IsPrivate)
            return new FollowRequestResult { Success = false, ErrorMessage = "You can follow public accounts directly." };

        // Check block relationship
        if (await IsBlockedAsync(senderId, receiverId))
            return new FollowRequestResult { Success = false, ErrorMessage = "You cannot send a request to this user due to a block." };

        // Check if already following
        if (await IsFollowingAsync(senderId, receiverId))
            return new FollowRequestResult { Success = false, ErrorMessage = "You are already following this user." };

        // Check if pending request exists (unique constraint handles this, but we check first)
        var existingRequest = await _unitOfWork.FollowRequests
            .FirstOrDefaultAsync(fr => fr.SenderId == senderId && fr.ReceiverId == receiverId);

        if (existingRequest != null)
            return new FollowRequestResult { Success = false, ErrorMessage = "A follow request is already pending." };

        // Create FollowRequest
        var followRequest = new FollowRequest
        {
            SenderId = senderId,
            ReceiverId = receiverId,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.FollowRequests.AddAsync(followRequest);

        // Create notification
        var sender = await _userManager.FindByIdAsync(senderId);
        var notificationMsg = $"{sender?.FullName ?? sender?.UserName ?? "Someone"} wants to follow you.";
        await _unitOfWork.Notifications.AddAsync(new Notification
        {
            UserId = receiverId,
            ActorId = senderId,
            Message = notificationMsg,
            CreatedAt = DateTime.UtcNow,
            IsRead = false
        });

        await _unitOfWork.CompleteAsync();

        var pendingCount = await _unitOfWork.FollowRequests
            .CountAsync(fr => fr.ReceiverId == receiverId);

        return new FollowRequestResult
        {
            Success = true,
            Message = "Follow request sent.",
            FollowRequestId = followRequest.Id,
            PendingRequestCount = pendingCount
        };
    }

    public async Task<FollowRequestResult> AcceptFollowRequestAsync(string receiverId, int followRequestId)
    {
        var followRequest = await _unitOfWork.FollowRequests
            .FirstOrDefaultAsync(fr => fr.Id == followRequestId && fr.ReceiverId == receiverId);

        if (followRequest == null)
            return new FollowRequestResult { Success = false, ErrorMessage = "Follow request not found." };

        // Create Follow record
        var existingFollow = await _unitOfWork.Follows.FirstOrDefaultAsync(f =>
            f.FollowerId == followRequest.SenderId && f.FollowingId == followRequest.ReceiverId);

        if (existingFollow == null)
        {
            var follow = new Follow
            {
                FollowerId = followRequest.SenderId,
                FollowingId = followRequest.ReceiverId,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Follows.AddAsync(follow);
        }

        // Pending-only lifecycle: accepted requests are removed.
        _unitOfWork.FollowRequests.Remove(followRequest);

        // Create notification for sender
        var receiver = await _userManager.FindByIdAsync(receiverId);
        var notificationMsg = $"{receiver?.FullName ?? receiver?.UserName ?? "Someone"} accepted your follow request.";
        await _unitOfWork.Notifications.AddAsync(new Notification
        {
            UserId = followRequest.SenderId,
            ActorId = receiverId,
            Message = notificationMsg,
            CreatedAt = DateTime.UtcNow,
            IsRead = false
        });

        await _unitOfWork.CompleteAsync();

        var pendingCount = await _unitOfWork.FollowRequests
            .CountAsync(fr => fr.ReceiverId == receiverId);

        return new FollowRequestResult
        {
            Success = true,
            Message = "Follow request accepted.",
            PendingRequestCount = pendingCount
        };
    }

    public async Task<FollowRequestResult> RejectFollowRequestAsync(string receiverId, int followRequestId)
    {
        var followRequest = await _unitOfWork.FollowRequests
            .FirstOrDefaultAsync(fr => fr.Id == followRequestId && fr.ReceiverId == receiverId);

        if (followRequest == null)
            return new FollowRequestResult { Success = false, ErrorMessage = "Follow request not found." };

        // Pending-only lifecycle: rejected requests are removed.
        _unitOfWork.FollowRequests.Remove(followRequest);

        var receiver = await _userManager.FindByIdAsync(receiverId);
        await _unitOfWork.Notifications.AddAsync(new Notification
        {
            UserId = followRequest.SenderId,
            ActorId = receiverId,
            Message = $"{receiver?.FullName ?? receiver?.UserName ?? "Someone"} rejected your follow request.",
            CreatedAt = DateTime.UtcNow,
            IsRead = false
        });

        await _unitOfWork.CompleteAsync();

        var pendingCount = await _unitOfWork.FollowRequests
            .CountAsync(fr => fr.ReceiverId == receiverId);

        return new FollowRequestResult
        {
            Success = true,
            Message = "Follow request rejected.",
            PendingRequestCount = pendingCount
        };
    }

    public async Task<List<FollowRequestDto>> GetPendingRequestsAsync(string userId)
    {
        var requests = await _unitOfWork.FollowRequests
            .FindAsync(fr => fr.ReceiverId == userId,
                       ["Sender"]);

        var orderedRequests = requests.OrderByDescending(fr => fr.CreatedAt).ToList();

        return orderedRequests.Select(fr => new FollowRequestDto
        {
            Id = fr.Id,
            SenderId = fr.SenderId,
            SenderUsername = fr.Sender.UserName ?? string.Empty,
            SenderFullName = fr.Sender.FullName,
            SenderProfilePicture = fr.Sender.ProfilePictureUrl,
            CreatedAt = fr.CreatedAt
        }).ToList();
    }

    // ==================== Query Methods ====================

    public async Task<bool> IsFollowingAsync(string followerId, string followingId)
    {
        return await _unitOfWork.Follows
            .AnyAsync(f => f.FollowerId == followerId && f.FollowingId == followingId);
    }

    public async Task<bool> HasPendingRequestAsync(string senderId, string receiverId)
    {
        return await _unitOfWork.FollowRequests
            .AnyAsync(fr => fr.SenderId == senderId && fr.ReceiverId == receiverId);
    }

    public async Task<bool> IsFollowedByAsync(string userId, string followerId)
    {
        return await _unitOfWork.Follows
            .AnyAsync(f => f.FollowerId == followerId && f.FollowingId == userId);
    }

    public async Task<FollowStatusDto> GetFollowStatusAsync(string currentUserId, string targetUserId)
    {
        var isFollowing = await IsFollowingAsync(currentUserId, targetUserId);
        var hasPendingRequest = await HasPendingRequestAsync(currentUserId, targetUserId);
        var isFollowedBy = await IsFollowedByAsync(currentUserId, targetUserId);
        var isBlocked = await IsBlockedAsync(currentUserId, targetUserId);
        var followerCount = await GetFollowerCountAsync(targetUserId);
        var followingCount = await GetFollowingCountAsync(targetUserId);

        return new FollowStatusDto
        {
            IsFollowing = isFollowing,
            HasPendingRequest = hasPendingRequest,
            IsFollowedBy = isFollowedBy,
            IsBlocked = isBlocked,
            FollowerCount = followerCount,
            FollowingCount = followingCount
        };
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

    // ==================== Helper Methods ====================

    private async Task<bool> IsBlockedAsync(string userId1, string userId2)
    {
        return await _unitOfWork.Blocks.AnyAsync(b =>
            (b.BlockerId == userId1 && b.BlockedId == userId2) ||
            (b.BlockerId == userId2 && b.BlockedId == userId1));
    }

    /// <summary>
    /// Legacy method for backward compatibility. DO NOT use in new code.
    /// Use FollowAsync and UnfollowAsync instead.
    /// </summary>
    [Obsolete("Use FollowAsync or UnfollowAsync instead")]
    public async Task<FollowResult> ToggleFollowAsync(string currentUserId, string targetUserId)
    {
        // Check if already following
        var isCurrentlyFollowing = await IsFollowingAsync(currentUserId, targetUserId);
        
        FollowResult result;
        if (isCurrentlyFollowing)
        {
            // Unfollow
            result = await UnfollowAsync(currentUserId, targetUserId);
            result.IsFollowing = false;
        }
        else
        {
            // Follow
            result = await FollowAsync(currentUserId, targetUserId);
            result.IsFollowing = true;
        }

        return result;
    }

    public async Task<List<string>> GetFollowerIdsAsync(string userId)
    {
        var follows = await _unitOfWork.Follows.FindAsync(f => f.FollowingId == userId);
        return follows.Select(f => f.FollowerId).ToList();
    }
}
