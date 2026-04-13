namespace InstagramClone.Interfaces;

public interface IPostInteractionService
{
    Task<(bool liked, int count)> ToggleLikeAsync(int postId, string userId);
    Task<Comment> AddCommentAsync(int postId, string userId, string content);
    Task<bool> DeleteCommentAsync(int commentId, string userId);
    Task<bool> UpdateCommentAsync(int commentId, string userId, string newContent);
    Task<int> GetCommentCountAsync(int postId);
    Task<string?> GetPostOwnerIdAsync(int postId);
}
