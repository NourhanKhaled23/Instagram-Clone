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
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        var result = await _interactionService.ToggleLikeAsync(postId, userId);

        return Json(new { liked = result.liked, count = result.count });
    }
}
