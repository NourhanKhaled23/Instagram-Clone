using InstagramClone.ViewModels.Chat;

namespace InstagramClone.Services;

public class ChatService(
    ApplicationDbContext context,
    IBlockService blockService,
    ChatConnectionManager connectionManager) : IChatService
{
    public async Task<IReadOnlyList<ChatConversationViewModel>> GetConversationsAsync(string currentUserId)
    {
        var conversations = await context.Conversations
            .AsNoTracking()
            .Where(c => c.User1Id == currentUserId || c.User2Id == currentUserId)
            .Select(c => new
            {
                c.Id,
                OtherUserId = c.User1Id == currentUserId ? c.User2.Id : c.User1.Id,
                OtherUserName = c.User1Id == currentUserId ? c.User2.UserName : c.User1.UserName,
                OtherFullName = c.User1Id == currentUserId ? c.User2.FullName : c.User1.FullName,
                OtherProfilePictureUrl = c.User1Id == currentUserId ? c.User2.ProfilePictureUrl : c.User1.ProfilePictureUrl,
                LastMessage = c.Messages
                    .OrderByDescending(m => m.CreatedAt)
                    .Select(m => new { m.Content, m.CreatedAt })
                    .FirstOrDefault(),
                UnreadCount = c.Messages.Count(m => m.ReceiverId == currentUserId && !m.IsSeen)
            })
            .OrderByDescending(c => c.LastMessage != null ? c.LastMessage.CreatedAt : DateTime.MinValue)
            .ToListAsync();

        return conversations.Select(c => new ChatConversationViewModel
        {
            Id = c.Id,
            OtherUserId = c.OtherUserId,
            UserName = c.OtherUserName ?? "user",
            FullName = c.OtherFullName,
            ProfilePictureUrl = c.OtherProfilePictureUrl,
            LastMessagePreview = string.IsNullOrWhiteSpace(c.LastMessage?.Content) ? "No messages yet" : c.LastMessage.Content,
            LastMessageAt = c.LastMessage?.CreatedAt,
            UnreadCount = c.UnreadCount,
            IsOnline = connectionManager.IsOnline(c.OtherUserId)
        }).ToList();
    }

    public Task<Conversation?> GetConversationForUserAsync(int conversationId, string currentUserId)
    {
        return context.Conversations
            .Include(c => c.User1)
            .Include(c => c.User2)
            .FirstOrDefaultAsync(c => c.Id == conversationId &&
                                      (c.User1Id == currentUserId || c.User2Id == currentUserId));
    }

    public async Task<Conversation> GetOrCreateConversationAsync(string currentUserId, string otherUserId)
    {
        if (currentUserId == otherUserId)
            throw new InvalidOperationException("You cannot start a conversation with yourself.");

        var otherUserExists = await context.Users.AnyAsync(u => u.Id == otherUserId);
        if (!otherUserExists)
            throw new InvalidOperationException("The selected user does not exist.");

        if (await blockService.IsBlockedAsync(currentUserId, otherUserId))
            throw new InvalidOperationException("Messaging is unavailable between these users.");

        var (user1Id, user2Id) = SortParticipantIds(currentUserId, otherUserId);
        var conversation = await context.Conversations
            .FirstOrDefaultAsync(c => c.User1Id == user1Id && c.User2Id == user2Id);

        if (conversation != null)
            return conversation;

        conversation = new Conversation
        {
            User1Id = user1Id,
            User2Id = user2Id,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        context.Conversations.Add(conversation);
        await context.SaveChangesAsync();
        return conversation;
    }

    public async Task<IReadOnlyList<ChatMessageViewModel>> GetMessagesAsync(int conversationId, string currentUserId, int take = 50, int? beforeMessageId = null)
    {
        var conversation = await GetConversationForUserAsync(conversationId, currentUserId);
        if (conversation == null)
            return [];

        var query = context.Messages
            .AsNoTracking()
            .Where(m => m.ConversationId == conversationId);

        if (beforeMessageId.HasValue)
        {
            var beforeMessage = await context.Messages
                .AsNoTracking()
                .Where(m => m.ConversationId == conversationId && m.Id == beforeMessageId.Value)
                .Select(m => new { m.CreatedAt })
                .FirstOrDefaultAsync();

            if (beforeMessage != null)
                query = query.Where(m => m.CreatedAt < beforeMessage.CreatedAt);
        }

        var messages = await query
            .OrderByDescending(m => m.CreatedAt)
            .Take(take)
            .OrderBy(m => m.CreatedAt)
            .Select(m => new ChatMessageViewModel
            {
                Id = m.Id,
                ConversationId = m.ConversationId,
                SenderId = m.SenderId,
                ReceiverId = m.ReceiverId,
                Content = m.Content,
                CreatedAt = m.CreatedAt,
                IsMine = m.SenderId == currentUserId,
                IsDelivered = m.IsDelivered,
                IsSeen = m.IsSeen
            })
            .ToListAsync();

        return messages;
    }

    public async Task<Message> SaveMessageAsync(int conversationId, string senderId, string content, bool isDelivered)
    {
        var conversation = await GetConversationForUserAsync(conversationId, senderId);
        if (conversation == null)
            throw new UnauthorizedAccessException("You are not a participant in this conversation.");

        var receiverId = conversation.User1Id == senderId ? conversation.User2Id : conversation.User1Id;
        if (await blockService.IsBlockedAsync(senderId, receiverId))
            throw new InvalidOperationException("Messaging is unavailable between these users.");

        var now = DateTime.UtcNow;
        var message = new Message
        {
            ConversationId = conversation.Id,
            SenderId = senderId,
            ReceiverId = receiverId,
            Content = content.Trim(),
            CreatedAt = now,
            IsDelivered = isDelivered,
            DeliveredAt = isDelivered ? now : null
        };

        conversation.UpdatedAt = now;
        context.Messages.Add(message);
        await context.SaveChangesAsync();
        return message;
    }

    public async Task<IReadOnlyList<(int ConversationId, string SenderId)>> MarkMessagesDeliveredAsync(string receiverId)
    {
        var now = DateTime.UtcNow;
        var messages = await context.Messages
            .Where(m => m.ReceiverId == receiverId && !m.IsDelivered)
            .ToListAsync();

        foreach (var message in messages)
        {
            message.IsDelivered = true;
            message.DeliveredAt = now;
        }

        await context.SaveChangesAsync();

        return messages
            .Select(m => (m.ConversationId, m.SenderId))
            .Distinct()
            .ToList();
    }

    public async Task<int> MarkMessagesSeenAsync(int conversationId, string currentUserId)
    {
        var conversation = await GetConversationForUserAsync(conversationId, currentUserId);
        if (conversation == null)
            return 0;

        var now = DateTime.UtcNow;
        var unseenMessages = await context.Messages
            .Where(m => m.ConversationId == conversationId && m.ReceiverId == currentUserId && !m.IsSeen)
            .ToListAsync();

        foreach (var message in unseenMessages)
        {
            message.IsDelivered = true;
            message.DeliveredAt ??= now;
            message.IsSeen = true;
            message.SeenAt = now;
        }

        await context.SaveChangesAsync();
        return unseenMessages.Count;
    }

    private static (string User1Id, string User2Id) SortParticipantIds(string firstUserId, string secondUserId)
    {
        return string.CompareOrdinal(firstUserId, secondUserId) <= 0
            ? (firstUserId, secondUserId)
            : (secondUserId, firstUserId);
    }
}
