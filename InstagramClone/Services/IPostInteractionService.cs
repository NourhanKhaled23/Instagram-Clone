namespace InstagramClone.Services;

public interface IPostInteractionService
{
    Task<(bool liked, int count)> ToggleLikeAsync(int postId, string userId);
}
