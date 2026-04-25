using InstagramClone.ViewModels.Stories;
using InstagramClone.Utilities;

namespace InstagramClone.Interfaces;

public interface IStoryService
{
    Task<ServiceResult<int>> CreateAsync(string userId, CreateStoryViewModel model);
    Task<ServiceResult<List<StoryUserViewModel>>> GetFeedStoriesAsync(string? currentUserId);
    Task<ServiceResult<bool>> MarkAsSeenAsync(string currentUserId, int storyId);
    Task<ServiceResult<bool>> ReactAsync(string currentUserId, int storyId, string emoji);
    Task<ServiceResult<bool>> UpdateAsync(string currentUserId, int storyId, UpdateStoryViewModel model);
    Task<ServiceResult<object>> DeleteAsync(string currentUserId, int storyId);
    Task<ServiceResult<StoryUserViewModel>> GetStoriesByUserAsync(string currentUserId, string targetUserId);
}
