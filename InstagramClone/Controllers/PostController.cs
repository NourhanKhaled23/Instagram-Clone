namespace InstagramClone.Controllers;

public class PostController(ApplicationDbContext context, IMediaService mediaService) : Controller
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
            UserId = "user-1",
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
}
