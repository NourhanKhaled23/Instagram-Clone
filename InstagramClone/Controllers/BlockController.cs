using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace InstagramClone.Controllers;

[Authorize(Roles = "User")]
public class BlockController(IBlockService blockService, UserManager<ApplicationUser> userManager) : Controller
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleBlock(string userId)
    {
        var currentUserId = userManager.GetUserId(User);
        if (string.IsNullOrEmpty(currentUserId)) return Unauthorized();

        if (currentUserId == userId) return BadRequest("You cannot block yourself.");

        var isBlocked = await blockService.IsBlockedAsync(currentUserId, userId);

        if (isBlocked)
        {
            await blockService.UnblockUserAsync(currentUserId, userId);
            return Json(new { blocked = false, message = "User unblocked successfully." });
        }
        else
        {
            await blockService.BlockUserAsync(currentUserId, userId);
            return Json(new { blocked = true, message = "User blocked successfully." });
        }
    }
}
