using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace InstagramClone.ViewComponents
{
    [ViewComponent(Name = "SidebarProfile")]
    public class SidebarProfileComponent(UserManager<ApplicationUser> userManager) : ViewComponent
    {
        private readonly UserManager<ApplicationUser> _userManager = userManager;

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var claimsPrincipal = User as ClaimsPrincipal;
            var userId = claimsPrincipal?.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId ?? string.Empty);

            return View(new SidebarProfileModel
            {
                ProfilePictureUrl = user?.ProfilePictureUrl ?? "~/images/default-avatar.svg"
            });
        }
    }

    public class SidebarProfileModel
    {
        public string ProfilePictureUrl { get; set; } = "~/images/default-avatar.svg";
    }
}
