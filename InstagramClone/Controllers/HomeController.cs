using InstagramClone.Models;
using InstagramClone.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace InstagramClone.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var posts = _context.Posts
            .Include(p => p.User)
            .OrderByDescending(p => p.CreatedAt)
            .ToList();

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
                        CreatedAtText = post.CreatedAt.ToLocalTime().ToString("g")
                    };
                })
                .ToList()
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

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
