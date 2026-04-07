namespace InstagramClone.Entities;

public class Follow
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }

    // The user who is following
    public string FollowerId { get; set; } = string.Empty;

    // The user being followed
    public string FollowingId { get; set; } = string.Empty;

    // Navigation properties
    public ApplicationUser Follower { get; set; } = null!;
    public ApplicationUser Following { get; set; } = null!;
}
