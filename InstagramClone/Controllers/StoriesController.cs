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
}
