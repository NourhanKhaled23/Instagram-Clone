namespace InstagramClone.Models;

public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }
    public string? Bio { get; set; }
    public string? ProfilePictureUrl { get; set; }
    public string? Gender { get; set; }
    public bool IsPrivate { get; set; } = false;
    public DateTime CreatedAt { get; set; }

    //for verfiy
    public bool IsVerified { get; set; } = false;
    public string? StripeSubscriptionId { get; set; }


    // Navigation properties
    public ICollection<Post> Posts { get; set; } = new List<Post>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<Like> Likes { get; set; } = new List<Like>();

    // Users this user is following
    public ICollection<Follow> Following { get; set; } = new List<Follow>();

    // Users who follow this user
    public ICollection<Follow> Followers { get; set; } = new List<Follow>();

    // Users this user has blocked
    public ICollection<Block> BlockedUsers { get; set; } = new List<Block>();

    // Users who have blocked this user
    public ICollection<Block> BlockedBy { get; set; } = new List<Block>();

    // Follow requests sent by this user
    public ICollection<FollowRequest> SentFollowRequests { get; set; } = new List<FollowRequest>();

    // Follow requests received by this user
    public ICollection<FollowRequest> ReceivedFollowRequests { get; set; } = new List<FollowRequest>();

    // Visit counter Navigation properties
    public ICollection<ProfileVisit> VisitsMade { get; set; } = new List<ProfileVisit>();
    public ICollection<ProfileVisit> VisitsReceived { get; set; } = new List<ProfileVisit>();

    // Post Report Navigation properties
    public ICollection<PostReport> PostReports { get; set; } = new List<PostReport>();
}

