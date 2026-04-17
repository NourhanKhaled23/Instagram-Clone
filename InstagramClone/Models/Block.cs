namespace InstagramClone.Models;

public class Block
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }

    // User who is performing the block
    public string BlockerId { get; set; } = string.Empty;
    public ApplicationUser Blocker { get; set; } = null!;

    // User who is being blocked
    public string BlockedId { get; set; } = string.Empty;
    public ApplicationUser Blocked { get; set; } = null!;
}
