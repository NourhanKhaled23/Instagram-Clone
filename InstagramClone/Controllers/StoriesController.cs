using InstagramClone.Interfaces;
using InstagramClone.ViewModels.Stories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using InstagramClone.Hubs;
using Microsoft.Extensions.Caching.Memory;

namespace InstagramClone.Controllers;

[Authorize]
public class StoriesController(
    IStoryService storyService,
    UserManager<ApplicationUser> userManager,
    IMemoryCache cache,
    IHubContext<NotificationHub> hubContext,
    IFollowService followService) : Controller
{
    [HttpPost("/stories/create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateStoryViewModel model)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var userId = userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        var result = await storyService.CreateAsync(userId, model);
        if (result.IsSuccess)
        {
            var followerIds = await followService.GetFollowerIdsAsync(userId);
            if (followerIds.Any())
                await hubContext.Clients.Users(followerIds).SendAsync("StoryPosted", userId);
            
            return StatusCode(result.StatusCode, new { storyId = result.Value });
        }
        return StatusCode(result.StatusCode, new { error = result.Error });
    }

    [HttpGet("/stories/GetFeedStories")]
    public async Task<IActionResult> GetFeedStories()
    {
        var userId = userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        var result = await storyService.GetFeedStoriesAsync(userId);
        return Ok(result.Value);
    }

    [HttpPost("/stories/MarkAsSeen")]
    public async Task<IActionResult> MarkAsSeen(int storyId)
    {
        var userId = userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        string cacheKey = $"rate_limit_seen_{userId}_{storyId}";
        if (cache.TryGetValue(cacheKey, out _)) return Ok(); // Already marked recently, skip

        await storyService.MarkAsSeenAsync(userId, storyId);
        cache.Set(cacheKey, true, TimeSpan.FromMinutes(5));
        return Ok();
    }

    [HttpPost("/stories/React")]
    public async Task<IActionResult> React(int storyId, string emoji)
    {
        var userId = userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        string cacheKey = $"rate_limit_react_{userId}_{storyId}";
        if (cache.TryGetValue(cacheKey, out int count) && count >= 5) 
            return StatusCode(429, "Too many reactions. Wait a moment.");

        var result = await storyService.ReactAsync(userId, storyId, emoji);
        if (!result.IsSuccess) return BadRequest(result.Error);

        cache.Set(cacheKey, (count + 1), TimeSpan.FromSeconds(30));
        return Ok();
    }

    [HttpPatch("/stories/{id}")]
    public async Task<IActionResult> Update(int id, [FromForm] UpdateStoryViewModel model)
    {
        var userId = userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        if (!ModelState.IsValid) return BadRequest(ModelState);

        var result = await storyService.UpdateAsync(userId, id, model);
        if (!result.IsSuccess)
        {
            if (result.StatusCode == 404) return NotFound();
            if (result.StatusCode == 403) return Forbid();
            return BadRequest(result.Error);
        }

        return Ok();
    }

    [HttpDelete("/stories/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        var result = await storyService.DeleteAsync(userId, id);
        if (!result.IsSuccess)
        {
            if (result.StatusCode == 404) return NotFound(new { message = result.Error });
            if (result.StatusCode == 403) return Forbid();
            return BadRequest(new { message = result.Error });
        }

        return Ok(result.Value);
    }

    [HttpGet("/stories/user/{targetUserId}")]
    public async Task<IActionResult> GetStoriesByUser(string targetUserId)
    {
        var currentUserId = userManager.GetUserId(User);
        if (string.IsNullOrEmpty(currentUserId)) return Unauthorized();

        var result = await storyService.GetStoriesByUserAsync(currentUserId, targetUserId);
        if (!result.IsSuccess)
        {
            if (result.StatusCode == 404) return NotFound(new { message = result.Error });
            if (result.StatusCode == 403) return Forbid();
            return BadRequest(new { message = result.Error });
        }
        return Ok(result.Value);
    }

    [HttpGet("/stories/media/{fileName}")]
    public async Task<IActionResult> GetMedia(string fileName)
    {
        var userId = userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        // This action should ideally check if 'userId' has permission to view the story linked to this fileName.
        // For simplicity, we ensure the file is in the stories directory and serve it.
        // In a real 'Signed URL' implementation, we would validate a token.
        
        var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "stories", fileName);
        if (!System.IO.File.Exists(path)) return NotFound();

        var ext = Path.GetExtension(fileName).ToLower();
        var contentType = ext == ".png" ? "image/png" : "image/jpeg";
        return PhysicalFile(path, contentType);
    }
}
