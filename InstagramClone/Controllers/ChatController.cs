using System.Security.Claims;
using InstagramClone.ViewModels.Chat;

namespace InstagramClone.Controllers;

[Authorize]
public class ChatController(IChatService chatService, UserManager<ApplicationUser> userManager) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(int? id)
    {
        var currentUserId = GetCurrentUserId();
        if (currentUserId == null)
            return Challenge();

        var conversations = await chatService.GetConversationsAsync(currentUserId);
        var activeConversationId = id ?? conversations.FirstOrDefault()?.Id;

        ChatConversationViewModel? activeConversation = null;
        IReadOnlyList<ChatMessageViewModel> messages = [];

        if (activeConversationId.HasValue)
        {
            var conversation = await chatService.GetConversationForUserAsync(activeConversationId.Value, currentUserId);
            if (conversation == null)
                return NotFound();

            activeConversation = conversations.FirstOrDefault(c => c.Id == conversation.Id);
            messages = await chatService.GetMessagesAsync(conversation.Id, currentUserId);
        }

        var vm = new ChatIndexViewModel
        {
            CurrentUserId = currentUserId,
            Conversations = conversations,
            ActiveConversation = activeConversation,
            Messages = messages
        };

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> With(string userId)
    {
        var currentUserId = GetCurrentUserId();
        if (currentUserId == null)
            return Challenge();

        try
        {
            var conversation = await chatService.GetOrCreateConversationAsync(currentUserId, userId);
            return RedirectToAction(nameof(Index), new { id = conversation.Id });
        }
        catch (InvalidOperationException ex)
        {
            TempData["ChatError"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpGet]
    public async Task<IActionResult> Messages(int id, int? beforeMessageId)
    {
        var currentUserId = GetCurrentUserId();
        if (currentUserId == null)
            return Unauthorized();

        var messages = await chatService.GetMessagesAsync(id, currentUserId, 30, beforeMessageId);
        return Json(messages);
    }

    [HttpGet]
    public async Task<IActionResult> SearchUsers(string term)
    {
        var currentUserId = GetCurrentUserId();
        if (currentUserId == null)
            return Unauthorized();

        if (string.IsNullOrWhiteSpace(term))
            return Json(Array.Empty<object>());

        var normalizedTerm = term.Trim();
        var users = await userManager.Users
            .AsNoTracking()
            .Where(u => u.Id != currentUserId &&
                        u.UserName != null &&
                        u.UserName.Contains(normalizedTerm))
            .OrderBy(u => u.UserName)
            .Take(8)
            .Select(u => new
            {
                u.Id,
                u.UserName,
                u.FullName,
                u.ProfilePictureUrl
            })
            .ToListAsync();

        return Json(users);
    }

    private string? GetCurrentUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier);
}
