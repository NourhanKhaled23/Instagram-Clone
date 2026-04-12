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
        // 1. Check for existing like
        var existingLike = await _unitOfWork.Likes
            .FirstOrDefaultAsync(l => l.PostId == postId && l.UserId == userId);

        if (existingLike != null)
        {
            // UNLIKE Logic
            _unitOfWork.Likes.Remove(existingLike);
            await _unitOfWork.CompleteAsync();
            
            var count = await _unitOfWork.Likes.CountAsync(l => l.PostId == postId);
            return (false, count);
        }

        // 2. LIKE Logic
        var post = await _unitOfWork.Posts.GetByIdAsync(postId);
        if (post == null) throw new Exception("Post not found");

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

    public async Task<Comment> AddCommentAsync(int postId, string userId, string content)
    {
        var comment = new Comment
        {
            PostId = postId,
            UserId = userId,
            Content = content,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Comments.AddAsync(comment);

        // Notify post owner
        var post = await _unitOfWork.Posts.GetByIdAsync(postId);
        if (post != null && post.UserId != userId)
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
        return comment;
    }

    public async Task<bool> DeleteCommentAsync(int commentId, string userId)
    {
        var comment = await _unitOfWork.Comments.GetByIdAsync(commentId);
        if (comment == null || comment.UserId != userId) return false;

        _unitOfWork.Comments.Remove(comment);
        return await _unitOfWork.CompleteAsync() > 0;
    }
}