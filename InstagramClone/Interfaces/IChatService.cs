using InstagramClone.ViewModels.Chat;

namespace InstagramClone.Interfaces;

public interface IChatService
{
    Task<IReadOnlyList<ChatConversationViewModel>> GetConversationsAsync(string currentUserId);
    Task<Conversation?> GetConversationForUserAsync(int conversationId, string currentUserId);
    Task<Conversation> GetOrCreateConversationAsync(string currentUserId, string otherUserId);
    Task<IReadOnlyList<ChatMessageViewModel>> GetMessagesAsync(int conversationId, string currentUserId, int take = 50, int? beforeMessageId = null);
    Task<Message> SaveMessageAsync(int conversationId, string senderId, string content, bool isDelivered);
    Task<IReadOnlyList<(int ConversationId, string SenderId)>> MarkMessagesDeliveredAsync(string receiverId);
    Task<int> MarkMessagesSeenAsync(int conversationId, string currentUserId);
}
