using System.Security.Claims;
using InstagramClone.Services;
using InstagramClone.ViewModels.Chat;
using Microsoft.AspNetCore.SignalR;

namespace InstagramClone.Hubs;

[Authorize]
public class ChatHub(IChatService chatService, ChatConnectionManager connectionManager) : Hub
{
    public override async Task OnConnectedAsync()
    {
        var userId = GetCurrentUserId();
        if (!string.IsNullOrWhiteSpace(userId))
        {
            connectionManager.AddConnection(userId, Context.ConnectionId);
            await Groups.AddToGroupAsync(Context.ConnectionId, UserGroup(userId));
            await Clients.Others.SendAsync("UserOnline", userId);

            var deliveredConversations = await chatService.MarkMessagesDeliveredAsync(userId);
            foreach (var delivery in deliveredConversations)
            {
                await Clients.Group(UserGroup(delivery.SenderId))
                    .SendAsync("MessagesDelivered", delivery.ConversationId, userId);
            }
        }

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userId = GetCurrentUserId();
        if (!string.IsNullOrWhiteSpace(userId))
        {
            connectionManager.RemoveConnection(userId, Context.ConnectionId);
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, UserGroup(userId));

            if (!connectionManager.IsOnline(userId))
                await Clients.Others.SendAsync("UserOffline", userId);
        }

        await base.OnDisconnectedAsync(exception);
    }

    public async Task SendMessage(int conversationId, string content)
    {
        var senderId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(senderId))
            throw new HubException("You must be signed in to send messages.");

        if (string.IsNullOrWhiteSpace(content))
            throw new HubException("Message cannot be empty.");

        if (content.Length > 2000)
            throw new HubException("Message cannot exceed 2000 characters.");

        var conversation = await chatService.GetConversationForUserAsync(conversationId, senderId);
        if (conversation == null)
            throw new HubException("Conversation was not found.");

        var receiverId = conversation.User1Id == senderId ? conversation.User2Id : conversation.User1Id;
        var receiverConnections = connectionManager.GetConnections(receiverId);
        var message = await chatService.SaveMessageAsync(conversationId, senderId, content, receiverConnections.Count > 0);

        var payload = new ChatMessageViewModel
        {
            Id = message.Id,
            ConversationId = message.ConversationId,
            SenderId = message.SenderId,
            ReceiverId = message.ReceiverId,
            Content = message.Content,
            CreatedAt = message.CreatedAt,
            IsDelivered = message.IsDelivered,
            IsSeen = message.IsSeen
        };

        await Clients.Group(UserGroup(senderId)).SendAsync("ReceiveMessage", payload);
        await Clients.Group(UserGroup(receiverId)).SendAsync("ReceiveMessage", payload);
    }

    public async Task MarkSeen(int conversationId)
    {
        var currentUserId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(currentUserId))
            return;

        var conversation = await chatService.GetConversationForUserAsync(conversationId, currentUserId);
        if (conversation == null)
            return;

        var seenCount = await chatService.MarkMessagesSeenAsync(conversationId, currentUserId);
        if (seenCount == 0)
            return;

        var otherUserId = conversation.User1Id == currentUserId ? conversation.User2Id : conversation.User1Id;
        await Clients.Group(UserGroup(otherUserId)).SendAsync("MessagesSeen", conversationId, currentUserId);
        await Clients.Group(UserGroup(currentUserId)).SendAsync("ConversationSeen", conversationId);
    }

    public async Task Typing(int conversationId, bool isTyping)
    {
        var currentUserId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(currentUserId))
            return;

        var conversation = await chatService.GetConversationForUserAsync(conversationId, currentUserId);
        if (conversation == null)
            return;

        var receiverId = conversation.User1Id == currentUserId ? conversation.User2Id : conversation.User1Id;
        await Clients.Group(UserGroup(receiverId)).SendAsync("UserTyping", conversationId, currentUserId, isTyping);
    }

    private string? GetCurrentUserId() => Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);

    private static string UserGroup(string userId) => $"user:{userId}";
}
