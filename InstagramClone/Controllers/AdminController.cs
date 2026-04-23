using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace InstagramClone.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext context;
        private readonly IMapper mapper;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly IUnitOfWork unit;

        public AdminController(ApplicationDbContext context, IMapper mapper, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IUnitOfWork _unit)
        {
            this.context = context;
            this.mapper = mapper;
            this.userManager = userManager;
            this.signInManager = signInManager;
            unit = _unit;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<IActionResult> Dashboard()
        {
            var admin = await userManager.GetUserAsync(User);
            var reports = await unit.PostReports.GetAllAsync();
            var reportVMs = mapper.Map<List<PostReportViewModel>>(reports);
            foreach (var vm in reportVMs)
                vm.ReportCount = reports.Count(r => r.PostId == vm.PostId);

            var admins = await userManager.GetUsersInRoleAsync("Admin");

            var model = new AdminDashboardViewModel
            {
                UserName = admin.UserName ?? "",
                FullName = admin.FullName,
                ProfilePictureUrl = admin.ProfilePictureUrl,
                Bio = admin.Bio,
                CreatedAt = admin.CreatedAt,
                TotalUsers = await context.Users.CountAsync(),
                TotalPosts = await context.Posts.CountAsync(),
                TotalReports = reports.Count(),
                Reports = reportVMs,
                Admins = mapper.Map<List<AdminUserViewModel>>(admins)
            };

            return View(model);
        }

        [HttpGet]
        [Authorize(Roles = "SuperAdmin")]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> AddAdmin(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Register", model);
            }
            var user = mapper.Map<ApplicationUser>(model);
            var result = await userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, SystemRoles.Admin.ToString());
                TempData["CreationSuccess"] = "Admin created successfully";
                return RedirectToAction("Dashboard", "Admin");
            }
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View("Register", model);
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Delete(string id)
        {
            var admin = await userManager.FindByIdAsync(id);
            if (admin == null)
            {
                TempData["Error"] = "Admin Is Not Found";
                return RedirectToAction("Dashboard");
            }
            await userManager.DeleteAsync(admin);
            await unit.CompleteAsync();
            TempData["Success"] = "Admin deleted successfully";
            return RedirectToAction("Dashboard");
        }
    }
}
