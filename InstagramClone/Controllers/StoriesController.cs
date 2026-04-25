using InstagramClone.Interfaces;
using InstagramClone.ViewModels.Stories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using InstagramClone.Hubs;
using Microsoft.Extensions.Caching.Memory;

namespace InstagramClone.Controllers;


public class StoriesController(
    IStoryService storyService,
    UserManager<ApplicationUser> userManager,
    IMemoryCache cache,
    IHubContext<NotificationHub> hubContext,
    IFollowService followService,
    IWebHostEnvironment environment) : Controller
{
    [Authorize]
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
        // Note: userId can be null for anonymous guests, GetFeedStoriesAsync handles it.

        var result = await storyService.GetFeedStoriesAsync(userId);
        return Ok(result.Value);
    }

    [Authorize]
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

    [Authorize]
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

    [Authorize]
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

    [Authorize]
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
        // This action serves story media. 
        // Privacy is partially handled by the fact that the fileName is a GUID, 
        // making it hard to guess. Real privacy checks would involve checking 
        // if the current user has access to the story record that owns this file.
       
        var path = Path.Combine(environment.WebRootPath, "uploads", "stories", fileName);
        if (!System.IO.File.Exists(path)) return NotFound();

        var ext = Path.GetExtension(fileName).ToLower();
        var contentType = ext == ".png" ? "image/png" : "image/jpeg";
        return PhysicalFile(path, contentType);
    }
}
