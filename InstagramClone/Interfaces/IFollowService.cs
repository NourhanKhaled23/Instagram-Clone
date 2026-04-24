namespace InstagramClone.Interfaces;

/// <summary>
/// Result of a follow action
/// </summary>
public class FollowResult
{
    public bool Success { get; set; } = true;
    public string? ErrorMessage { get; set; }
    public string? Message { get; set; }
    public int FollowerCount { get; set; }
    public int FollowingCount { get; set; }

    // Backward compatibility properties
    [Obsolete("Use FollowerCount instead")]
    public int TargetFollowerCount => FollowerCount;
    
    [Obsolete("Use FollowingCount instead")]
    public int TargetFollowingCount => FollowingCount;
    
    [Obsolete("Use Message instead")]
    public string? NotificationMessage => Message;
    
    [Obsolete("Use IsFollowingValue instead")]
    public bool IsFollowing { get; set; }
}

/// <summary>
/// Result of a follow request action
/// </summary>
public class FollowRequestResult
{
    public bool Success { get; set; } = true;
    public string? ErrorMessage { get; set; }
    public string? Message { get; set; }
    public int? FollowRequestId { get; set; }
    public int PendingRequestCount { get; set; }
}

/// <summary>
/// Follow status information for a user
/// </summary>
public class FollowStatusDto
{
    public bool IsFollowing { get; set; }
    public bool HasPendingRequest { get; set; }
    public bool IsFollowedBy { get; set; }
    public bool IsBlocked { get; set; }
    public int FollowerCount { get; set; }
    public int FollowingCount { get; set; }
}

public interface IFollowService
{
    // ==================== Direct Follow/Unfollow ====================
    /// <summary>
    /// Follow a user. If target is public, creates Follow immediately.
    /// If target is private, creates FollowRequest (Pending).
    /// </summary>
    Task<FollowResult> FollowAsync(string currentUserId, string targetUserId);

    /// <summary>
    /// Unfollow a user. Removes Follow record and any pending FollowRequest.
    /// </summary>
    Task<FollowResult> UnfollowAsync(string currentUserId, string targetUserId);

    // ==================== Follow Requests ====================
    /// <summary>
    /// Send a follow request to a private account.
    /// Only valid if target is private and no pending request exists.
    /// </summary>
    Task<FollowRequestResult> SendFollowRequestAsync(string senderId, string receiverId);

    /// <summary>
    /// Accept a follow request from another user.
    /// Converts FollowRequest to Follow relationship.
    /// </summary>
    Task<FollowRequestResult> AcceptFollowRequestAsync(string receiverId, int followRequestId);

    /// <summary>
    /// Reject a follow request from another user.
    /// Deletes the FollowRequest.
    /// </summary>
    Task<FollowRequestResult> RejectFollowRequestAsync(string receiverId, int followRequestId);

    /// <summary>
    /// Get all pending follow requests for a user.
    /// </summary>
    Task<List<FollowRequestDto>> GetPendingRequestsAsync(string userId);

    // ==================== Query Methods ====================
    /// <summary>
    /// Check if user1 is following user2.
    /// </summary>
    Task<bool> IsFollowingAsync(string followerId, string followingId);

    /// <summary>
    /// Check if there's a pending follow request from sender to receiver.
    /// </summary>
    Task<bool> HasPendingRequestAsync(string senderId, string receiverId);

    /// <summary>
    /// Check if user1 is followed by user2 (user2 follows user1).
    /// </summary>
    Task<bool> IsFollowedByAsync(string userId, string followerId);

    /// <summary>
    /// Get complete follow status between two users.
    /// </summary>
    Task<FollowStatusDto> GetFollowStatusAsync(string currentUserId, string targetUserId);

    /// <summary>
    /// Get follower count for a user.
    /// </summary>
    Task<int> GetFollowerCountAsync(string userId);

    /// <summary>
    /// Get following count for a user.
    /// </summary>
    Task<int> GetFollowingCountAsync(string userId);

    /// <summary>
    /// Returns a list of suggested users to follow based on friends-of-friends and popularity.
    /// Excludes the current user, already followed users, and blocked relationships.
    /// </summary>
    Task<List<ApplicationUser>> GetSuggestedUsersAsync(string? userId, int count);

    /// <summary>
    /// Legacy method for backward compatibility. DO NOT use in new code.
    /// Use FollowAsync and UnfollowAsync instead.
    /// </summary>
    [Obsolete("Use FollowAsync or UnfollowAsync instead")]
    Task<FollowResult> ToggleFollowAsync(string currentUserId, string targetUserId);

    /// <summary>
    /// Get a list of IDs of users who follow the given user.
    /// </summary>
    Task<List<string>> GetFollowerIdsAsync(string userId);
}

/// <summary>
/// DTO for pending follow requests
/// </summary>
public class FollowRequestDto
{
    public int Id { get; set; }
    public string SenderId { get; set; } = string.Empty;
    public string SenderUsername { get; set; } = string.Empty;
    public string? SenderFullName { get; set; }
    public string? SenderProfilePicture { get; set; }
    public DateTime CreatedAt { get; set; }
}
