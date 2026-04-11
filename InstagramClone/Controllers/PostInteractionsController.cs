namespace InstagramClone.Controllers;

[Authorize]
public class PostInteractionsController(
    IPostInteractionService interactionService,
    UserManager<ApplicationUser> userManager)
    : Controller
{
    [HttpPost]
    public async Task<IActionResult> ToggleLike(int postId)
    {
        // TODO: Implement logic
        return Json(new { });
    }

    [HttpPost]
    public async Task<IActionResult> AddComment(int postId, string content)
    {
        // TODO: Implement logic
        return Json(new { });
    }

    [HttpPost]
    public async Task<IActionResult> DeleteComment(int commentId)
    {
        // TODO: Implement logic
        return Json(new { });
    }
}