namespace InstagramClone.Controllers;

[Authorize]
public class PostInteractionsController(
    IPostInteractionService interactionService,
    UserManager<ApplicationUser> userManager)
    : Controller
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleLike(int postId)
    {
        var userId = userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        var result = await interactionService.ToggleLikeAsync(postId, userId);

        return Json(new { liked = result.liked, count = result.count });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddComment(int postId, string content)
    {
        if (string.IsNullOrWhiteSpace(content)) return BadRequest("Comment cannot be empty.");

        var userId = userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        var comment = await interactionService.AddCommentAsync(postId, userId, content);

        return Json(new
        {
            id = comment.Id,
            content = comment.Content,
            userName = User.Identity?.Name ?? "user",
            createdAt = comment.CreatedAt.ToString("g")
        });
    }

    [HttpPost]
    public async Task<IActionResult> DeleteComment(int commentId)
    {
        var userId = userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        var success = await interactionService.DeleteCommentAsync(commentId, userId);
        if (!success) return BadRequest("Unable to delete comment.");

        return Json(new { success = true });
    }
}