using InstagramClone.Interfaces;
using InstagramClone.Models;
using InstagramClone.Repositories;
using InstagramClone.ViewModels.Stories;
using InstagramClone.Utilities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;

namespace InstagramClone.Services;

public class StoryService(
    IUnitOfWork unitOfWork,
    IWebHostEnvironment environment,
    UserManager<ApplicationUser> userManager) : IStoryService
{
    private const long MaxFileSize = 5 * 1024 * 1024;
    private const int DailyLimit = 10;
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png" };

    public async Task<ServiceResult<int>> CreateAsync(string userId, CreateStoryViewModel model)
    {
        if (model.StoryType != "image" && model.StoryType != "text")
            return ServiceResult<int>.Failure("Invalid story type.");

        if (model.StoryType == "image")
        {
            var imageResult = await ValidateImageAsync(model.Image);
            if (!imageResult.IsSuccess) return ServiceResult<int>.Failure(imageResult.Error!);
        }
        else
        {
            var textResult = ValidateTextStory(model);
            if (!textResult.IsSuccess) return ServiceResult<int>.Failure(textResult.Error!);
        }

        var lastStory = (await unitOfWork.Stories.FindAsync(s => s.UserId == userId && !s.IsDeleted)).OrderByDescending(s => s.CreatedAt).FirstOrDefault();
        if (lastStory != null && (DateTime.UtcNow - lastStory.CreatedAt).TotalSeconds < 30)
            return ServiceResult<int>.Failure("Wait 30 seconds before posting again.", 429);

        var today = DateTime.UtcNow.AddDays(-1);
        var userStoriesToday = await unitOfWork.Stories.FindAsync(s => s.UserId == userId && s.CreatedAt >= today && !s.IsDeleted);
        if (userStoriesToday.Count() >= DailyLimit)
            return ServiceResult<int>.Failure("Daily limit reached (10 stories).", 429);

        string? mediaUrl = null;
        if (model.StoryType == "image")
        {
            mediaUrl = await SaveImageAsync(model.Image!);
        }

        var story = new Story
        {
            UserId = userId,
            StoryType = model.StoryType,
            MediaUrl = mediaUrl ?? "",
            TextContent = model.StoryType == "image" ? model.CaptionOverlay : model.TextContent,
            BgColor = model.StoryType == "text" ? model.BgColor : null,
            TextColor = model.StoryType == "text" ? model.TextColor : null,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddHours(24)
        };

        await unitOfWork.Stories.AddAsync(story);
        await unitOfWork.CompleteAsync();

        return ServiceResult<int>.Success(story.Id, 201);
    }

    public async Task<ServiceResult<StoryUserViewModel>> GetStoriesByUserAsync(string currentUserId, string targetUserId)
    {
        var now = DateTime.UtcNow;

        // Block check
        var isBlocked = (await unitOfWork.Blocks.FindAsync(b => 
            (b.BlockerId == currentUserId && b.BlockedId == targetUserId) || 
            (b.BlockerId == targetUserId && b.BlockedId == currentUserId))).Any();
        
        if (isBlocked) return ServiceResult<StoryUserViewModel>.Failure("Blocked", 403);

        // Fetch target user and check privacy
        var targetUser = await userManager.FindByIdAsync(targetUserId);
        if (targetUser == null) return ServiceResult<StoryUserViewModel>.Failure("User not found", 404);

        if (targetUser.IsPrivate && currentUserId != targetUserId)
        {
            var isFollowing = (await unitOfWork.Follows.FindAsync(f => 
                f.FollowerId == currentUserId && f.FollowingId == targetUserId)).Any();
            
            if (!isFollowing) return ServiceResult<StoryUserViewModel>.Failure("Follow user to see their stories", 403);
        }

        var stories = await unitOfWork.Stories.FindAsync(
            s => s.UserId == targetUserId && s.ExpiresAt > now && !s.IsDeleted,
            new[] { "User", "Views", "Reactions" }
        );

        if (!stories.Any()) return ServiceResult<StoryUserViewModel>.Failure("No active stories", 404);

        var user = stories.First().User;
        var vm = new StoryUserViewModel
        {
            UserId = targetUserId,
            Username = user.UserName ?? "User",
            AvatarUrl = user.ProfilePictureUrl,
            Stories = stories.OrderBy(s => s.CreatedAt).Select(s => new StoryItemViewModel
            {
                StoryId = s.Id,
                MediaUrl = s.MediaUrl,
                StoryType = s.StoryType,
                TextContent = s.TextContent,
                BgColor = s.BgColor,
                TextColor = s.TextColor,
                IsEdited = s.IsEdited,
                TimeLeft = GetTimeLeft(s.ExpiresAt),
                TimeAgo = GetTimeAgo(s.CreatedAt),
                HasSeen = s.Views.Any(v => v.ViewerId == currentUserId)
            }).ToList()
        };

        return ServiceResult<StoryUserViewModel>.Success(vm);
    }

    public async Task<ServiceResult<List<StoryUserViewModel>>> GetFeedStoriesAsync(string? currentUserId)
    {
        var now = DateTime.UtcNow;

        if (string.IsNullOrEmpty(currentUserId))
        {
            // Anonymous User: Show public stories from non-private accounts
            var publicStoriesData = await unitOfWork.Stories.Query()
                .Where(s => !s.User.IsPrivate && s.ExpiresAt > now && !s.IsDeleted)
                .OrderByDescending(s => s.CreatedAt)
                .Take(50) // Limit for performance
                .Select(s => new
                {
                    s.Id,
                    s.UserId,
                    s.User.UserName,
                    s.User.ProfilePictureUrl,
                    s.MediaUrl,
                    s.StoryType,
                    s.TextContent,
                    s.BgColor,
                    s.TextColor,
                    s.IsEdited,
                    s.CreatedAt,
                    s.ExpiresAt,
                    HasSeen = false,
                    ViewCount = 0
                })
                .ToListAsync();

            var publicGrouped = publicStoriesData
                .GroupBy(s => s.UserId)
                .Select(g => new StoryUserViewModel
                {
                    UserId = g.Key,
                    Username = g.First().UserName ?? "User",
                    AvatarUrl = g.First().ProfilePictureUrl,
                    Stories = g.OrderBy(s => s.CreatedAt).Select(s => new StoryItemViewModel
                    {
                        StoryId = s.Id,
                        MediaUrl = s.MediaUrl,
                        StoryType = s.StoryType,
                        TextContent = s.TextContent,
                        BgColor = s.BgColor,
                        TextColor = s.TextColor,
                        IsEdited = s.IsEdited,
                        TimeLeft = GetTimeLeft(s.ExpiresAt),
                        TimeAgo = GetTimeAgo(s.CreatedAt),
                        HasSeen = false,
                        ViewCount = 0,
                        Viewers = new List<ViewerItemViewModel>(),
                        Reactions = new List<ReactionGroupItem>()
                    }).ToList()
                })
                .ToList();

            return ServiceResult<List<StoryUserViewModel>>.Success(publicGrouped);
        }

        // Authenticated User: Show following + own stories
        // Get blocked users
        var blockedUsers = await unitOfWork.Blocks.FindAsync(b => b.BlockerId == currentUserId || b.BlockedId == currentUserId);
        var blockedIds = blockedUsers.Select(b => b.BlockerId == currentUserId ? b.BlockedId : b.BlockerId).ToList();

        // Get following users
        var following = await unitOfWork.Follows.FindAsync(f => f.FollowerId == currentUserId && !blockedIds.Contains(f.FollowingId));
        var followingIds = following.Select(f => f.FollowingId).ToList();
        followingIds.Add(currentUserId);

        // Optimize query using projection
        var activeStoriesData = await unitOfWork.Stories.Query()
            .Where(s => followingIds.Contains(s.UserId) && s.ExpiresAt > now && !s.IsDeleted && !blockedIds.Contains(s.UserId))
            .Select(s => new
            {
                s.Id,
                s.UserId,
                s.User.UserName,
                s.User.ProfilePictureUrl,
                s.MediaUrl,
                s.StoryType,
                s.TextContent,
                s.BgColor,
                s.TextColor,
                s.IsEdited,
                s.CreatedAt,
                s.ExpiresAt,
                HasSeen = s.Views.Any(v => v.ViewerId == currentUserId),
                ViewCount = s.UserId == currentUserId ? s.Views.Count(v => v.ViewerId != currentUserId) : 0
            })
            .ToListAsync();

        var grouped = activeStoriesData
            .GroupBy(s => s.UserId)
            .Select(g => new StoryUserViewModel
            {
                UserId = g.Key,
                Username = g.First().UserName ?? "User",
                AvatarUrl = g.First().ProfilePictureUrl,
                Stories = g.OrderBy(s => s.CreatedAt).Select(s => new StoryItemViewModel
                {
                    StoryId = s.Id,
                    MediaUrl = s.MediaUrl,
                    StoryType = s.StoryType,
                    TextContent = s.TextContent,
                    BgColor = s.BgColor,
                    TextColor = s.TextColor,
                    IsEdited = s.IsEdited,
                    TimeLeft = GetTimeLeft(s.ExpiresAt),
                    TimeAgo = GetTimeAgo(s.CreatedAt),
                    HasSeen = s.HasSeen,
                    ViewCount = s.ViewCount,
                    Viewers = new List<ViewerItemViewModel>(),
                    Reactions = new List<ReactionGroupItem>()
                }).ToList()
            })
            .OrderBy(u => u.UserId == currentUserId ? 0 : 1)
            .ThenBy(u => u.Stories.All(s => s.HasSeen) ? 1 : 0)
            .ToList();

        // Populate insights for the current user's stories (Owner Mode)
        var currentUserGroup = grouped.FirstOrDefault(g => g.UserId == currentUserId);
        if (currentUserGroup != null && currentUserGroup.Stories.Any())
        {
            var myStoryIds = currentUserGroup.Stories.Select(s => s.StoryId).ToList();

            var views = await unitOfWork.StoryViews.Query()
                .Where(v => myStoryIds.Contains(v.StoryId) && v.ViewerId != currentUserId)
                .Include(v => v.Viewer)
                .ToListAsync();

            var reactions = await unitOfWork.StoryReactions.Query()
                .Where(r => myStoryIds.Contains(r.StoryId))
                .ToListAsync();

            foreach (var story in currentUserGroup.Stories)
            {
                story.Viewers = views.Where(v => v.StoryId == story.StoryId)
                    .OrderByDescending(v => v.ViewedAt)
                    .Select(v => new ViewerItemViewModel
                    {
                        UserId = v.ViewerId,
                        Username = v.Viewer?.UserName ?? "User",
                        AvatarUrl = v.Viewer?.ProfilePictureUrl,
                        ViewedAt = v.ViewedAt
                    }).ToList();

                story.Reactions = reactions.Where(r => r.StoryId == story.StoryId)
                    .GroupBy(r => r.Emoji)
                    .Select(rg => new ReactionGroupItem
                    {
                        Emoji = rg.Key,
                        Count = rg.Count()
                    })
                    .OrderByDescending(rg => rg.Count)
                    .ToList();
            }
        }

        return ServiceResult<List<StoryUserViewModel>>.Success(grouped);
    }

    public async Task<ServiceResult<bool>> MarkAsSeenAsync(string currentUserId, int storyId)
    {
        var existing = await unitOfWork.StoryViews.FirstOrDefaultAsync(v => v.StoryId == storyId && v.ViewerId == currentUserId);
        if (existing != null) return ServiceResult<bool>.Success(true);

        var view = new StoryView { StoryId = storyId, ViewerId = currentUserId, ViewedAt = DateTime.UtcNow };
        await unitOfWork.StoryViews.AddAsync(view);
        await unitOfWork.CompleteAsync();
        return ServiceResult<bool>.Success(true);
    }

    public async Task<ServiceResult<bool>> ReactAsync(string currentUserId, int storyId, string emoji)
    {
        var story = await unitOfWork.Stories.GetByIdAsync(storyId);
        
        if (story == null || story.IsDeleted) return ServiceResult<bool>.Failure("Story not found", 404);
        if (story.ExpiresAt <= DateTime.UtcNow) return ServiceResult<bool>.Failure("This story has expired", 400);
        if (story.UserId == currentUserId) return ServiceResult<bool>.Failure("Cannot react to own story", 400);

        if (!StoryConstants.AllowedEmojis.Contains(emoji)) return ServiceResult<bool>.Failure("Invalid emoji", 400);

        var existingReactions = await unitOfWork.StoryReactions.FindAsync(r => r.StoryId == storyId && r.UserId == currentUserId);
        var existingReaction = existingReactions.FirstOrDefault();
        
        if (existingReaction != null)
        {
            if (existingReaction.Emoji == emoji)
            {
                unitOfWork.StoryReactions.Remove(existingReaction);
            }
            else
            {
                existingReaction.Emoji = emoji;
                existingReaction.ReactedAt = DateTime.UtcNow;
                unitOfWork.StoryReactions.Update(existingReaction);
            }
        }
        else
        {
            var reaction = new StoryReaction { StoryId = storyId, UserId = currentUserId, Emoji = emoji, ReactedAt = DateTime.UtcNow };
            await unitOfWork.StoryReactions.AddAsync(reaction);
            
            // Optionally, create a notification here, but StoryId is not supported in Notification model.
        }
        
        await unitOfWork.CompleteAsync();
        return ServiceResult<bool>.Success(true);
    }

    public async Task<ServiceResult<bool>> UpdateAsync(string currentUserId, int storyId, UpdateStoryViewModel model)
    {
        var story = await unitOfWork.Stories.GetByIdAsync(storyId);
        
        if (story == null || story.IsDeleted) return ServiceResult<bool>.Failure("Story not found", 404);
        if (story.ExpiresAt < DateTime.UtcNow) return ServiceResult<bool>.Failure("Story has expired", 400);
        if (story.UserId != currentUserId) return ServiceResult<bool>.Failure("Forbidden", 403);

        if (story.StoryType == "text")
        {
            story.TextContent = model.TextContent;
            story.BgColor = model.BgColor;
            story.TextColor = model.TextColor;
        }
        else
        {
            story.TextContent = model.CaptionOverlay; // Note: Caption overlay uses TextContent column
        }

        story.IsEdited = true;
        story.UpdatedAt = DateTime.UtcNow;

        unitOfWork.Stories.Update(story);
        await unitOfWork.CompleteAsync();

        return ServiceResult<bool>.Success(true);
    }

    public async Task<ServiceResult<object>> DeleteAsync(string currentUserId, int storyId)
    {
        var story = await unitOfWork.Stories.GetByIdAsync(storyId);
        
        if (story == null || story.IsDeleted) return ServiceResult<object>.Failure("Story not found or already deleted", 404);
        if (story.UserId != currentUserId) return ServiceResult<object>.Failure("Forbidden", 403);

        story.IsDeleted = true;
        story.UpdatedAt = DateTime.UtcNow;
        unitOfWork.Stories.Update(story);
        await unitOfWork.CompleteAsync();

        var hasMore = (await unitOfWork.Stories.FindAsync(s => 
            s.UserId == currentUserId && 
            !s.IsDeleted && 
            s.ExpiresAt > DateTime.UtcNow)).Any();

        return ServiceResult<object>.Success(new { hasMore = hasMore });
    }

    private string GetTimeLeft(DateTime expiresAt)
    {
        var span = expiresAt - DateTime.UtcNow;
        if (span.TotalHours >= 1) return $"Expires in {(int)span.TotalHours} hours";
        if (span.TotalMinutes >= 1) return $"Expires in {(int)span.TotalMinutes} minutes";
        return "Expired";
    }

    private string GetTimeAgo(DateTime createdAt)
    {
        var span = DateTime.UtcNow - createdAt;
        if (span.TotalHours >= 1) return $"{(int)span.TotalHours}h";
        if (span.TotalMinutes >= 1) return $"{(int)span.TotalMinutes}m";
        return "Just now";
    }

    private async Task<ServiceResult<bool>> ValidateImageAsync(IFormFile? file)
    {
        if (file == null || file.Length == 0) return ServiceResult<bool>.Failure("Image file is required.");
        if (file.Length > MaxFileSize) return ServiceResult<bool>.Failure("File size exceeds 5 MB.");
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext)) return ServiceResult<bool>.Failure("Only JPG and PNG are allowed.");

        using var stream = file.OpenReadStream();
        byte[] buffer = new byte[8];
        int bytesRead = await stream.ReadAsync(buffer, 0, 8);
        
        if (bytesRead < 4) return ServiceResult<bool>.Failure("Invalid image file content.");
        
        bool isJpeg = buffer[0] == 0xFF && buffer[1] == 0xD8 && buffer[2] == 0xFF;
        bool isPng = buffer[0] == 0x89 && buffer[1] == 0x50 && buffer[2] == 0x4E && buffer[3] == 0x47;
        
        if (!isJpeg && !isPng) return ServiceResult<bool>.Failure("Invalid image file content.");
        return ServiceResult<bool>.Success(true);
    }

    private ServiceResult<bool> ValidateTextStory(CreateStoryViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.TextContent)) return ServiceResult<bool>.Failure("Text content is required.");
        if (model.TextContent.Length > 200) return ServiceResult<bool>.Failure("Text content cannot exceed 200 chars.");
        if (string.IsNullOrEmpty(model.BgColor) || !Regex.IsMatch(model.BgColor, "^#[0-9A-Fa-f]{6}$")) return ServiceResult<bool>.Failure("Invalid BgColor.");
        if (string.IsNullOrEmpty(model.TextColor) || !Regex.IsMatch(model.TextColor, "^#[0-9A-Fa-f]{6}$")) return ServiceResult<bool>.Failure("Invalid TextColor.");
        return ServiceResult<bool>.Success(true);
    }

    private async Task<string> SaveImageAsync(IFormFile file)
    {
        var uploads = Path.Combine(environment.WebRootPath, "uploads", "stories");
        if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);
        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
        var filePath = Path.Combine(uploads, fileName);
        using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);
        return $"/stories/media/{fileName}";
    }
}
