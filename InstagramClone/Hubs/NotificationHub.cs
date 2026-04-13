using Microsoft.AspNetCore.SignalR;

namespace InstagramClone.Hubs;

public class NotificationHub : Hub
{
    // Groups for post-specific updates (Likes/Comments)
    public async Task JoinPostGroup(int postId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"Post_{postId}");
    }

    public async Task LeavePostGroup(int postId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Post_{postId}");
    }
}
