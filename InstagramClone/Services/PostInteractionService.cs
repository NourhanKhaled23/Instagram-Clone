namespace InstagramClone.Services;

public class PostInteractionService : IPostInteractionService
{
    private readonly IUnitOfWork _unitOfWork;

    public PostInteractionService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public Task<(bool liked, int count)> ToggleLikeAsync(int postId, string userId)
    {
        // TODO: Implement logic
        return Task.FromResult((false, 0));
    }

    public Task<Comment> AddCommentAsync(int postId, string userId, string content)
    {
        // TODO: Implement logic
        return Task.FromResult(new Comment());
    }

    public Task<bool> DeleteCommentAsync(int commentId, string userId)
    {
        // TODO: Implement logic
        return Task.FromResult(false);
    }
}
