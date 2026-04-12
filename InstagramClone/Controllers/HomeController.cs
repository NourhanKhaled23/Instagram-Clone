namespace InstagramClone.Controllers;

public class HomeController(
    ApplicationDbContext context, 
    UserManager<ApplicationUser> userManager) : Controller
{
    public async Task<IActionResult> Index()
    {
        var currentUserId = userManager.GetUserId(User);

        var posts = await context.Posts
            .Include(p => p.User)
            .Include(p => p.Likes)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        var feedModel = new HomeFeedViewModel
        {
            Stories = posts
                .Select(p => p.User?.UserName ?? "user")
                .Distinct()
                .Take(8)
                .Select(userName => new HomeStoryViewModel
                {
                    UserName = userName,
                    Initial = GetInitial(userName)
                })
                .ToList(),
            Posts = posts
                .Select(post =>
                {
                    var userName = post.User?.UserName ?? "unknown";
                    return new HomePostItemViewModel
                    {
                        Id = post.Id,
                        UserName = userName,
                        UserInitial = GetInitial(userName),
                        MediaUrl = post.MediaUrl,
                        IsImage = post.MediaType == MediaType.Image,
                        IsVideo = post.MediaType == MediaType.Video,
                        Caption = post.Caption,
                        CreatedAtText = GetTimeAgo(post.CreatedAt),
                        LikeCount = post.Likes.Count,
                        IsLikedByCurrentUser = post.Likes.Any(l => l.UserId == currentUserId)
                    };
                })
                .ToList()
        };

        return View(feedModel);
    }

    private static string GetTimeAgo(DateTime dateTime)
    {
        var span = DateTime.UtcNow - dateTime;
        if (span.TotalDays > 1) return dateTime.ToString("MMM d");
        if (span.TotalHours > 1) return $"{(int)span.TotalHours}h";
        if (span.TotalMinutes > 1) return $"{(int)span.TotalMinutes}m";
        return "Just now";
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

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}