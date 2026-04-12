namespace InstagramClone.Models;

public class Notification
{
    public int Id { get; set; }
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
    
    // The user who receives the notification (Post Owner)
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    // The user who triggered the notification (The Liker)
    public string ActorId { get; set; } = string.Empty;
    public ApplicationUser Actor { get; set; } = null!;

    public int? PostId { get; set; }
    public Post? Post { get; set; }
}
