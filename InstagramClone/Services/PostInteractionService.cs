using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace InstagramClone.Services;

public class PostInteractionService : IPostInteractionService
{
    private readonly IUnitOfWork _unitOfWork;

    public PostInteractionService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<(bool liked, int count)> ToggleLikeAsync(int postId, string userId)
    {
        var post = await _unitOfWork.Posts.GetByIdAsync(postId);
        if (post == null) throw new Exception("Post not found");

        // Check if blocked
        var isBlocked = await _unitOfWork.Blocks.AnyAsync(b => 
            (b.BlockerId == post.UserId && b.BlockedId == userId) || 
            (b.BlockerId == userId && b.BlockedId == post.UserId));

        if (isBlocked) throw new InvalidOperationException("Action blocked.");

        // 1. Check for existing like
        var existingLike = await _unitOfWork.Likes
            .FirstOrDefaultAsync(l => l.PostId == postId && l.UserId == userId);

        if (existingLike != null)
        {
            try 
            {
                // UNLIKE Logic
                _unitOfWork.Likes.Remove(existingLike);
                await _unitOfWork.CompleteAsync();
                var count = await _unitOfWork.Likes.CountAsync(l => l.PostId == postId);
                return (false, count);
            }
            catch (DbUpdateConcurrencyException)
            {
                // If already removed by another request, just return current count
                var count = await _unitOfWork.Likes.CountAsync(l => l.PostId == postId);
                return (false, count);
            }
        }

        // 2. LIKE Logic
        try 
        {
            var like = new Like
            {
                PostId = postId,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Likes.AddAsync(like);

            // 3. Notification Logic
            if (post.UserId != userId)
            {
                var notification = new Notification
                {
                    UserId = post.UserId,
                    ActorId = userId,
                    PostId = postId,
                    Message = "liked your post.",
                    CreatedAt = DateTime.UtcNow,
                    IsRead = false
                };
                await _unitOfWork.Notifications.AddAsync(notification);
            }

            await _unitOfWork.CompleteAsync();
            var newCount = await _unitOfWork.Likes.CountAsync(l => l.PostId == postId);
            return (true, newCount);
        }
        catch (Exception ex) when (ex.InnerException?.Message.Contains("UNIQUE") == true || ex.Message.Contains("UNIQUE") == true)
        {
            // If already added by another request matching the unique constraint, just return current count
            var currentCount = await _unitOfWork.Likes.CountAsync(l => l.PostId == postId);
            return (true, currentCount);
        }
    }

    public async Task<Comment> AddCommentAsync(int postId, string userId, string content)
    {
        var post = await _unitOfWork.Posts.GetByIdAsync(postId);
        if (post == null) throw new Exception("Post not found");

        // Check if blocked
        var isBlocked = await _unitOfWork.Blocks.AnyAsync(b => 
            (b.BlockerId == post.UserId && b.BlockedId == userId) || 
            (b.BlockerId == userId && b.BlockedId == post.UserId));

        if (isBlocked) throw new InvalidOperationException("Action blocked.");

        var comment = new Comment
        {
            PostId = postId,
            UserId = userId,
            Content = content,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Comments.AddAsync(comment);

        // Notify post owner
        if (post.UserId != userId)
        {
            await _unitOfWork.Notifications.AddAsync(new Notification
            {
                UserId = post.UserId,
                ActorId = userId,
                PostId = postId,
                Message = "commented on your post.",
                CreatedAt = DateTime.UtcNow,
                IsRead = false
            });
        }

        await _unitOfWork.CompleteAsync();
        
        // Reload to include User for the controller response
        return (await _unitOfWork.Comments.FirstOrDefaultAsync(c => c.Id == comment.Id, includes: new[] { "User" }))!;
    }

    public async Task<bool> DeleteCommentAsync(int commentId, string userId)
    {
        var comment = await _unitOfWork.Comments.FirstOrDefaultAsync(c => c.Id == commentId, includes: new[] { "Post" });
        if (comment == null) return false;

        // Requirement: Post owner can delete ANY comment, Commenter can delete ONLY their own.
        var isCommentOwner = comment.UserId == userId;
        var isPostOwner = comment.Post.UserId == userId;

        if (!isCommentOwner && !isPostOwner) return false;

        _unitOfWork.Comments.Remove(comment);
        return await _unitOfWork.CompleteAsync() > 0;
    }

    public async Task<bool> UpdateCommentAsync(int commentId, string userId, string newContent)
    {
        var comment = await _unitOfWork.Comments.GetByIdAsync(commentId);
        if (comment == null || comment.UserId != userId) return false;

        if (comment.Content == newContent) return true;

        comment.Content = newContent;
        _unitOfWork.Comments.Update(comment);
        return await _unitOfWork.CompleteAsync() > 0;
    }

    public async Task<int> GetCommentCountAsync(int postId)
    {
        return await _unitOfWork.Comments.CountAsync(c => c.PostId == postId);
    }

    public async Task<string?> GetPostOwnerIdAsync(int postId)
    {
        var post = await _unitOfWork.Posts.GetByIdAsync(postId);
        return post?.UserId;
    }
}