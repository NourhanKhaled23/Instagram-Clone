namespace InstagramClone.Entities;

public class Post
{
    public int Id { get; set; }
    public string? Caption { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // Foreign key
    public string UserId { get; set; } = string.Empty;

    // Navigation properties
    public ApplicationUser User { get; set; } = null!;
    public ICollection<PostMedia> Media { get; set; } = new List<PostMedia>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<Like> Likes { get; set; } = new List<Like>();
}
public enum MediaType
{
    Image,
    Video
}
