using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace InstagramClone.ViewComponents;

public class NotificationCountViewComponent(
    IUnitOfWork unitOfWork,
    UserManager<ApplicationUser> userManager) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var userName = User.Identity?.Name;
        if (string.IsNullOrEmpty(userName)) return Content("");

        var user = await userManager.FindByNameAsync(userName);
        if (user == null) return Content("");

        var unreadCount = await unitOfWork.Notifications.CountAsync(n => n.UserId == user.Id && !n.IsRead);

        return View(unreadCount);
    }
}
