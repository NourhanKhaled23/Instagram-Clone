using InstagramClone.ViewModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InstagramClone.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AccountController(UserManager<ApplicationUser> userManager1,SignInManager<ApplicationUser> signInManager,IWebHostEnvironment webHostEnvironment)
        {
            _userManager = userManager1;
            _signInManager = signInManager;
            _webHostEnvironment = webHostEnvironment;
        }
        [HttpGet]
        public IActionResult Register()
        {
       
            return View();
        }
        private async Task<string?> SaveProfilePictureAsync(IFormFile file)
        {
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
                return null;

            var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "profiles");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/images/profiles/{uniqueFileName}";
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) 
            {
                return View(model);
            

            }

            string? profilePictureUrl = null;
            if (model.ProfilePicture != null && model.ProfilePicture.Length > 0)
            {
                profilePictureUrl = await SaveProfilePictureAsync(model.ProfilePicture);

                if (profilePictureUrl == null)
                {
                    ModelState.AddModelError("ProfilePicture", "Only .jpg, .jpeg, .png, .webp are allowed");
                    return View(model);
                }
            }

            var user = new ApplicationUser()
            {

                FullName = model.FullName,
                UserName = model.UserName,
                Email = model.Email,
                CreatedAt = DateTime.UtcNow,
                ProfilePictureUrl = profilePictureUrl
            };
            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                await _signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToAction("Index", "Home");
            }
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }
        [HttpGet]
        public IActionResult Login() 
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password");
                return View(model);
            }
            var result = await _signInManager.PasswordSignInAsync(
            user.UserName!,
            model.Password,
            model.RememberMe,
            lockoutOnFailure: false
            );

            if (result.Succeeded)
            {

                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError(string.Empty, "Invalid email or password");
            return View(model);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }


        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Profile(string? username)
        {
            var targetUsername = username ?? User.Identity!.Name;

            var user = await _userManager.FindByNameAsync(targetUsername!);

              //      var user = await _context.Users
              //.Include(u => u.Posts)
              //.Include(u => u.Followers)
              //.Include(u => u.Following)
              //.FirstOrDefaultAsync(u => u.UserName == targetUsername);

            if (user == null)
                return NotFound();

            var vm = new ProfileViewModel
            {
                UserName = user.UserName!,
                FullName = user.FullName,
                Bio = user.Bio,
                ProfilePictureUrl = user.ProfilePictureUrl,
                CreatedAt = user.CreatedAt,
                PostsCount = user.Posts.Count,
                FollowersCount = user.Followers.Count,
                FollowingCount = user.Following.Count
            };

            return View(vm);
        }

    }
}
