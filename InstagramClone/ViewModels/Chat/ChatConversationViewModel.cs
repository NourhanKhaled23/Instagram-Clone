namespace InstagramClone.ViewModels.Chat;

public class ChatConversationViewModel
{
    public int Id { get; set; }
    public string OtherUserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public string? ProfilePictureUrl { get; set; }
    public string LastMessagePreview { get; set; } = "No messages yet";
    public DateTime? LastMessageAt { get; set; }
    public int UnreadCount { get; set; }
    public bool IsOnline { get; set; }
}
