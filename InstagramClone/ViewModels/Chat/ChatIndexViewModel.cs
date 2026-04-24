namespace InstagramClone.ViewModels.Chat;

public class ChatIndexViewModel
{
    public string CurrentUserId { get; set; } = string.Empty;
    public IReadOnlyList<ChatConversationViewModel> Conversations { get; set; } = [];
    public ChatConversationViewModel? ActiveConversation { get; set; }
    public IReadOnlyList<ChatMessageViewModel> Messages { get; set; } = [];
}
