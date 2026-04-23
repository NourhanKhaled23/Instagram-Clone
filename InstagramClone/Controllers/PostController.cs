namespace InstagramClone.Controllers;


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
    [Authorize(Roles = "User")]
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

    [HttpGet]
    public async Task<IActionResult> PostDetails(int id)
    {
        var post = await context.Posts
            .Include(p => p.User)
            .Include(p => p.Likes)
            .Include(p => p.Comments)
                .ThenInclude(c => c.User)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (post == null)
            return NotFound();

        var model = new HomePostItemViewModel
        {
            Id = post.Id,
            UserId = post.UserId,
            UserName = post.User?.UserName ?? "unknown",
            UserInitial = post.User?.UserName?[0].ToString().ToUpper() ?? "U",
            UserProfilePictureUrl = post.User?.ProfilePictureUrl,
            MediaUrl = post.MediaUrl,
            IsImage = post.MediaType == MediaType.Image,
            IsVideo = post.MediaType == MediaType.Video,
            Caption = post.Caption,
            CreatedAtText = DateTimeHelper.GetTimeAgo(post.CreatedAt),
            LikeCount = post.Likes.Count,
            CommentCount = post.Comments.Count,

            Comments = post.Comments
                .OrderBy(c => c.CreatedAt)
                .Select(c => new CommentViewModel
                {
                    Id = c.Id,
                    UserId = c.UserId,
                    UserName = c.User?.UserName ?? "user",
                    Content = c.Content,
                    CreatedAtText = DateTimeHelper.GetTimeAgo(c.CreatedAt)
                })
                .ToList()
        };

        return View("PostDetails", model);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> DeleteByReport(int id)
    {
       
        return RedirectToAction("Index", "Reports");
    }
}
