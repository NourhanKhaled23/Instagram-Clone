namespace InstagramClone.Models;

public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }
    public string? Bio { get; set; }
    public string? ProfilePictureUrl { get; set; }
    public string? Gender { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation properties
    public ICollection<Post> Posts { get; set; } = new List<Post>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<Like> Likes { get; set; } = new List<Like>();

    // Users this user is following
    public ICollection<Follow> Following { get; set; } = new List<Follow>();

    // Users who follow this user
    public ICollection<Follow> Followers { get; set; } = new List<Follow>();

    // Visit counter Navigation properties
    public ICollection<ProfileVisit> VisitsMade { get; set; }
    public ICollection<ProfileVisit> VisitsReceived { get; set; }
}
