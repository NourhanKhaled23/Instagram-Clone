namespace InstagramClone.Controllers;

public class HomeController(
    ApplicationDbContext context, 
    UserManager<ApplicationUser> userManager) : Controller
{
    public async Task<IActionResult> Index()
    {
        bool isAdmin = User.IsInRole("Admin") || User.IsInRole("SuperAdmin");
        if (isAdmin)
        {
            return RedirectToAction("Dashboard", "Admin");
        }
        var currentUserId = userManager.GetUserId(User);

        var postsQuery = context.Posts.AsQueryable();

        if (currentUserId != null)
        {
            // Get users blocked by current user and users who blocked current user
            var blockedUserIds = await context.Blocks
                .Where(b => b.BlockerId == currentUserId || b.BlockedId == currentUserId)
                .Select(b => b.BlockerId == currentUserId ? b.BlockedId : b.BlockerId)
                .ToListAsync();

            postsQuery = postsQuery.Where(p => !blockedUserIds.Contains(p.UserId));
        }

        var posts = await postsQuery
            .Include(p => p.User)
            .Include(p => p.Likes)
            .Include(p => p.Comments)
                .ThenInclude(c => c.User)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        var feedModel = new HomeFeedViewModel
        {
            Stories = posts
                .Select(p => p.User)
                .DistinctBy(u => u?.Id)
                .Take(8)
                .Select(user => new HomeStoryViewModel
                {
                    UserName = user?.UserName ?? "user",
                    Initial = GetInitial(user?.UserName ?? "user"),
                    ProfilePictureUrl = user?.ProfilePictureUrl
                })
                .ToList(),
            Posts = posts
                .Select(post =>
                {
                    var userName = post.User?.UserName ?? "unknown";
                    return new HomePostItemViewModel
                    {
                        Id = post.Id,
                        UserId = post.UserId,
                        UserName = userName,
                        UserInitial = GetInitial(userName),
                        UserProfilePictureUrl = post.User?.ProfilePictureUrl,
                        MediaUrl = post.MediaUrl,
                        IsImage = post.MediaType == MediaType.Image,
                        IsVideo = post.MediaType == MediaType.Video,
                        Caption = post.Caption,
                        CreatedAtText = DateTimeHelper.GetTimeAgo(post.CreatedAt),
                        LikeCount = post.Likes.Count,
                        CommentCount = post.Comments.Count,
                        IsLikedByCurrentUser = post.Likes.Any(l => l.UserId == currentUserId),
                        Comments = post.Comments
                            .OrderByDescending(c => c.CreatedAt)
                            .Take(3)
                            .Select(c => new CommentViewModel
                            {
                                Id = c.Id,
                                UserId = c.UserId,
                                UserName = c.User?.UserName ?? "user",
                                FullName = c.User?.FullName ?? (c.User?.UserName ?? "user"),
                                UserProfilePictureUrl = c.User?.ProfilePictureUrl,
                                Content = c.Content,
                                CreatedAtText = DateTimeHelper.GetTimeAgo(c.CreatedAt)
                            })
                            .Reverse() // Display in chronological order
                            .ToList()
                    };
                })
                .ToList(),
            SuggestedUsers = await context.Users
                .Where(u => u.Id != currentUserId)
                .OrderBy(u => Guid.NewGuid()) // Randomish selection
                .Take(5)
                .Select(u => new SuggestedUserViewModel
                {
                    UserId = u.Id,
                    UserName = u.UserName ?? "user",
                    FullName = u.FullName,
                    ProfilePictureUrl = u.ProfilePictureUrl
                })
                .ToListAsync()
        };

        return View(feedModel);
    }


    private static string GetInitial(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return "U";

        return value[..1].ToUpperInvariant();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [HttpGet("/about")]
    public IActionResult About()
    {
        return View();
    }

    [HttpGet("/help")]
    public IActionResult Help()
    {
        return View();
    }

    [HttpGet("/developer")]
    public IActionResult Developer()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}