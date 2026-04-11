using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InstagramClone.Controllers;

[Authorize]
public class PostInteractionsController : Controller
{
    private readonly IPostInteractionService _interactionService;
    private readonly UserManager<ApplicationUser> _userManager;

    public PostInteractionsController(IPostInteractionService interactionService, UserManager<ApplicationUser> userManager)
    {
        _interactionService = interactionService;
        _userManager = userManager;
    }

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
