using InstagramClone.Interfaces;
using InstagramClone.ViewModels.Stories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace InstagramClone.Controllers;

[Authorize]
public class StoriesController(
    IStoryService storyService,
    UserManager<ApplicationUser> userManager) : Controller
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
            return StatusCode(result.StatusCode, new { storyId = result.Value });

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

        await storyService.MarkAsSeenAsync(userId, storyId);
        return Ok();
    }

    [HttpPost("/stories/React")]
    public async Task<IActionResult> React(int storyId, string emoji)
    {
        var userId = userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        await storyService.ReactAsync(userId, storyId, emoji);
        return Ok();
    }
}
