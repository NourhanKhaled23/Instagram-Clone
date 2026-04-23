using InstagramClone.ViewModels.Post;
namespace InstagramClone.Controllers;

[Authorize]
public class PostController(
    ApplicationDbContext context,
    IMediaService mediaService,
    UserManager<ApplicationUser> userManager) : Controller
{
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreatePostViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var userId = userManager.GetUserId(User);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        if (model.MediaFile is null)
        {
            ModelState.AddModelError(nameof(model.MediaFile), "Please upload one media file");
            return View(model);
        }

        if (!MediaTypeHelper.TryGetMediaType(model.MediaFile, out var mediaType))
        {
            ModelState.AddModelError(nameof(model.MediaFile), "Unsupported media file type");
            return View(model);
        }

        var mediaUrl = await mediaService.UploadAsync(model.MediaFile);
        if (string.IsNullOrWhiteSpace(mediaUrl))
        {
            ModelState.AddModelError(nameof(model.MediaFile), "Failed to upload media file");
            return View(model);
        }

        var post = new Post
        {
            Caption = model.Caption,
            MediaUrl = mediaUrl,
            MediaType = mediaType,
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        context.Posts.Add(post);

        try
        {
            await context.SaveChangesAsync(HttpContext.RequestAborted);
        }
        catch
        {
            mediaService.Delete(mediaUrl);
            ModelState.AddModelError(string.Empty, "Something went wrong while creating the post. Please try again.");
            return View(model);
        }

        return RedirectToAction("Index", "Home");
    }
    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var post = await context.Posts
            .Include(p => p.User)
            .Include(p => p.Likes)
                .ThenInclude(l => l.User)
            .Include(p => p.Comments)
                .ThenInclude(c => c.User)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (post == null)
            return NotFound();

        var vm = new ViewModels.Post.PostDetailsViewModel
        {
            Id = post.Id,
            Caption = post.Caption,
            MediaUrl = post.MediaUrl,
            MediaType = post.MediaType,
            OwnerId = post.UserId,
            OwnerUserName = post.User.UserName ?? string.Empty,
            OwnerProfilePictureUrl = post.User.ProfilePictureUrl,
            LikesCount = post.Likes.Count,
            LikedUsers = post.Likes.Select(l => new ViewModels.Post.LikedUserViewModel
            {
                UserId = l.UserId,
                UserName = l.User.UserName ?? string.Empty,
                ProfilePictureUrl = l.User.ProfilePictureUrl
            }).ToList(),
            Comments = post.Comments.OrderBy(c => c.CreatedAt).Select(c => new PostCommentViewModel
            {
                Id = c.Id,
                Content = c.Content,
                UserId = c.UserId,
                UserName = c.User.UserName ?? string.Empty,
                ProfilePictureUrl = c.User.ProfilePictureUrl,
                CreatedAt = c.CreatedAt
            }).ToList(),
            CreatedAt = post.CreatedAt
        };

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = userManager.GetUserId(User);
        var post = await context.Posts.Include(p => p.User).FirstOrDefaultAsync(p => p.Id == id);
        if (post == null)
            return NotFound();
        if (post.UserId != userId)
            return Forbid();

        // Optionally show a confirmation view
        return View(post);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var userId = userManager.GetUserId(User);
        var post = await context.Posts.FirstOrDefaultAsync(p => p.Id == id);
        if (post == null)
            return NotFound();
        if (post.UserId != userId)
            return Forbid();

        context.Posts.Remove(post);
        await context.SaveChangesAsync(HttpContext.RequestAborted);

        // Redirect to profile page (assuming Account/Profile)
        return RedirectToAction("Profile", "Account", new { username = User.Identity?.Name });
    }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var userId = userManager.GetUserId(User);
        var post = await context.Posts.FirstOrDefaultAsync(p => p.Id == id);
        if (post == null)
            return NotFound();
        if (post.UserId != userId)
            return Forbid();

        var vm = new ViewModels.Post.EditPostViewModel
        {
            Id = post.Id,
            Caption = post.Caption ?? string.Empty
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ViewModels.Post.EditPostViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var userId = userManager.GetUserId(User);
        var post = await context.Posts.FirstOrDefaultAsync(p => p.Id == model.Id);
        if (post == null)
            return NotFound();
        if (post.UserId != userId)
            return Forbid();

        post.Caption = model.Caption;
        post.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync(HttpContext.RequestAborted);

        return RedirectToAction("Details", new { id = post.Id });
    }


}
