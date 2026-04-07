namespace InstagramClone.Entities;

public class Like
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }

    // Foreign keys
    public string UserId { get; set; } = string.Empty;
    public int PostId { get; set; }

    // Navigation properties
    public ApplicationUser User { get; set; } = null!;
    public Post Post { get; set; } = null!;
}
