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

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var vm = await context.Posts
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new PostDetailsViewModel
            {
                Id = p.Id,
                Caption = p.Caption,
                MediaUrl = p.MediaUrl,
                MediaType = p.MediaType,
                OwnerId = p.UserId,
                OwnerUserName = p.User.UserName ?? string.Empty,
                OwnerProfilePictureUrl = p.User.ProfilePictureUrl,
                LikesCount = p.Likes.Count,
                Comments = p.Comments
                    .OrderBy(c => c.CreatedAt)
                    .Select(c => new PostCommentViewModel
                    {
                        Id = c.Id,
                        Content = c.Content,
                        UserId = c.UserId,
                        UserName = c.User.UserName ?? string.Empty,
                        ProfilePictureUrl = c.User.ProfilePictureUrl,
                        CreatedAt = c.CreatedAt
                    })
                    .ToList(),
                CreatedAt = p.CreatedAt
            })
            .FirstOrDefaultAsync();

        if (vm == null)
            return NotFound();

        return View(vm);
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Likes(int id)
    {
        var postExists = await context.Posts.AsNoTracking().AnyAsync(p => p.Id == id);
        if (!postExists)
            return NotFound();

        var likedUsers = await context.Likes
            .AsNoTracking()
            .Where(l => l.PostId == id)
            .OrderByDescending(l => l.CreatedAt)
            .Select(l => new LikedUserViewModel
            {
                UserId = l.UserId,
                UserName = l.User.UserName ?? string.Empty,
                ProfilePictureUrl = l.User.ProfilePictureUrl
            })
            .ToListAsync();

        return PartialView("_LikedUsersList", likedUsers);
    }


    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var userId = userManager.GetUserId(User);
        var post = await context.Posts.FirstOrDefaultAsync(p => p.Id == id);

        if (post == null)
            return NotFound();

        bool isOwner = post.UserId == userId;
        bool isAdmin = User.IsInRole("Admin") || User.IsInRole("SuperAdmin");

        if (!isOwner && !isAdmin)
        {
            return Forbid();
        }

        context.Posts.Remove(post);
        await context.SaveChangesAsync(HttpContext.RequestAborted);

        if (isAdmin && !isOwner)
        {
            return RedirectToAction("Dashboard", "Admin");
        }

        return RedirectToAction("MyProfile", "Account");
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


    [HttpGet]
    [Route("reels")]
    public async Task<IActionResult> Reels()
    {
        var reels = await context.Posts
            .AsNoTracking()
            .Where(p => p.MediaType == MediaType.Video)
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new ReelViewModel
            {
                Id = p.Id,
                MediaUrl = string.IsNullOrEmpty(p.MediaUrl)
                    ? ""
                    : (p.MediaUrl.StartsWith("http")
                        ? p.MediaUrl
                        : "/" + p.MediaUrl.TrimStart('/')),

                Caption = p.Caption,

                UserName = p.User != null ? p.User.UserName : "unknown",
                ProfilePicture = p.User != null ? p.User.ProfilePictureUrl : null
            })
            .ToListAsync();

        return View(reels);
    }
}