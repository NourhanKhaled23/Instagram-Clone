namespace InstagramClone.Models;

public class FollowRequest
{
    public int Id { get; set; }

    // The user who is sending the follow request
    public string SenderId { get; set; } = string.Empty;

    // The user who will receive the follow request
    public string ReceiverId { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    // Navigation properties
    public ApplicationUser Sender { get; set; } = null!;
    public ApplicationUser Receiver { get; set; } = null!;
}
