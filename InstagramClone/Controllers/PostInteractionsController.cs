using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using InstagramClone.Models;
using InstagramClone.Interfaces;
using InstagramClone.ViewModels;
using InstagramClone.Hubs;
using InstagramClone.Helpers;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace InstagramClone.Controllers;

[Authorize(Roles = "User")]
public class PostInteractionsController(
    IPostInteractionService interactionService,
    UserManager<ApplicationUser> userManager,
    IHubContext<NotificationHub> hubContext,
    ICompositeViewEngine viewEngine)
    : Controller
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleLike(int postId)
    {
        var userId = userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        var result = await interactionService.ToggleLikeAsync(postId, userId);
        
        // Broadcast new like count to everyone watching this post
        await hubContext.Clients.All.SendAsync("UpdateLikeCount", postId, result.count);

        // Notify post owner if it's a new like
        if (result.liked)
        {
            var postOwnerId = await interactionService.GetPostOwnerIdAsync(postId);
            if (postOwnerId != null && postOwnerId != userId)
            {
                var user = await userManager.FindByIdAsync(userId);
                await hubContext.Clients.User(postOwnerId).SendAsync("NotifyNewNotification", 
                    $"{user?.FullName ?? user?.UserName ?? "Someone"} liked your post.");
            }
        }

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

        var model = new CommentViewModel
        {
            Id = comment.Id,
            UserId = comment.UserId,
            UserName = comment.User?.UserName ?? "user",
            FullName = comment.User?.FullName ?? (comment.User?.UserName ?? "user"),
            UserProfilePictureUrl = comment.User?.ProfilePictureUrl,
            Content = comment.Content,
            CreatedAtText = DateTimeHelper.GetTimeAgo(comment.CreatedAt)
        };

        var postOwnerId = await interactionService.GetPostOwnerIdAsync(postId);
        ViewData["PostOwnerId"] = postOwnerId;
        ViewData["PostId"] = postId;

        var count = await interactionService.GetCommentCountAsync(postId);
        
        // 1. Render HTML for the comment
        var html = await RenderPartialViewToString("_CommentItem", model);

        // 2. Broadcast comment to all clients
        await hubContext.Clients.All.SendAsync("ReceiveNewComment", postId, html, count);
        
        // 3. Notify post owner specifically (for the toast and badge)
        if (postOwnerId != null && postOwnerId != userId)
        {
            await hubContext.Clients.User(postOwnerId).SendAsync("NotifyNewNotification", 
                $"{model.FullName} commented on your post.");
        }

        Response.Headers.Append("X-Comment-Count", count.ToString());
        return Content(html, "text/html");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditComment(int commentId, string content)
    {
        if (string.IsNullOrWhiteSpace(content)) return BadRequest("Content cannot be empty.");
        
        var userId = userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        var success = await interactionService.UpdateCommentAsync(commentId, userId, content);
        if (!success) return BadRequest("Unable to edit comment.");

        // Broadcast edit to all clients
        await hubContext.Clients.All.SendAsync("CommentEdited", commentId, content);

        return Json(new { success = true, content });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteComment(int commentId, int postId)
    {
        var userId = userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        var success = await interactionService.DeleteCommentAsync(commentId, userId);
        if (!success) return BadRequest("Unable to delete comment.");

        var count = await interactionService.GetCommentCountAsync(postId);

        // Broadcast comment deletion and new count
        await hubContext.Clients.All.SendAsync("CommentDeleted", postId, commentId, count);

        return Json(new { success = true, commentCount = count });
    }

    private async Task<string> RenderPartialViewToString(string viewName, object model)
    {
        ViewData.Model = model;
        using var writer = new StringWriter();
        var viewResult = viewEngine.FindView(ControllerContext, viewName, false);

        if (!viewResult.Success) throw new Exception($"A view with the name {viewName} could not be found");

        var viewContext = new ViewContext(
            ControllerContext,
            viewResult.View,
            ViewData,
            TempData,
            writer,
            new HtmlHelperOptions()
        );

        await viewResult.View.RenderAsync(viewContext);
        return writer.GetStringBuilder().ToString();
    }
}