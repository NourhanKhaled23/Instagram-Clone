namespace InstagramClone.Models;

public class Conversation
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public string User1Id { get; set; } = string.Empty;
    public ApplicationUser User1 { get; set; } = null!;

    public string User2Id { get; set; } = string.Empty;
    public ApplicationUser User2 { get; set; } = null!;

    public ICollection<Message> Messages { get; set; } = new List<Message>();
}
