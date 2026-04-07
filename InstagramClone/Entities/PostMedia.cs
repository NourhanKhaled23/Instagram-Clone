namespace InstagramClone.Entities;

public class PostMedia
{
    public int Id { get; set; }
    public string Url { get; set; } = string.Empty;
    public MediaType Type { get; set; }
    public int Order { get; set; }
    public DateTime CreatedAt { get; set; }

    // Foreign key
    public int PostId { get; set; }

    // Navigation property
    public Post Post { get; set; } = null!;
}
