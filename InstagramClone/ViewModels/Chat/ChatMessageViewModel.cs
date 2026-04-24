namespace InstagramClone.ViewModels.Chat;

public class ChatMessageViewModel
{
    public int Id { get; set; }
    public int ConversationId { get; set; }
    public string SenderId { get; set; } = string.Empty;
    public string ReceiverId { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string TimeText => CreatedAt.ToLocalTime().ToString("h:mm tt");
    public bool IsMine { get; set; }
    public bool IsDelivered { get; set; }
    public bool IsSeen { get; set; }
    public string StatusText => IsSeen ? "Seen" : IsDelivered ? "Delivered" : "Sent";
}
