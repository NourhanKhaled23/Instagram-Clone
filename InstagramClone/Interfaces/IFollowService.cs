namespace InstagramClone.Interfaces;

public class FollowResult
{
    public bool IsFollowing { get; set; }
    public int TargetFollowerCount { get; set; }
    public int TargetFollowingCount { get; set; }
    public string? NotificationMessage { get; set; }
    public bool Success { get; set; } = true;
    public string? ErrorMessage { get; set; }
}

public interface IFollowService
{
    /// <summary>
    /// Toggles the follow state between the current user and the target user.
    /// Creates a notification on follow; removes the follow record on unfollow.
    /// </summary>
    Task<FollowResult> ToggleFollowAsync(string currentUserId, string targetUserId);

    /// <summary>
    /// Checks whether <paramref name="followerId"/> is following <paramref name="followingId"/>.
    /// </summary>
    Task<bool> IsFollowingAsync(string followerId, string followingId);

    /// <summary>
    /// Returns the follower count for a given user.
    /// </summary>
    Task<int> GetFollowerCountAsync(string userId);

    /// <summary>
    /// Returns the following count for a given user.
    /// </summary>
    Task<int> GetFollowingCountAsync(string userId);
    /// <summary>
    /// Returns a list of suggested users to follow based on friends-of-friends and popularity.
    /// Excludes the current user, already followed users, and blocked relationships.
    /// </summary>
    Task<List<ApplicationUser>> GetSuggestedUsersAsync(string? userId, int count);
}
