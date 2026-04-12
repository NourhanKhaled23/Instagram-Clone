using AutoMapper;
using InstagramClone.ViewModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace InstagramClone.Controllers
{
    public class AccountController : Controller
    {
        private readonly IMediaService _mediaService;
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AccountController(IMediaService mediaService, ApplicationDbContext context, IMapper mapper, UserManager<ApplicationUser> userManager1, SignInManager<ApplicationUser> signInManager, IWebHostEnvironment webHostEnvironment)
        {
            _mediaService = mediaService;
            _context = context;
            _mapper = mapper;
            _userManager = userManager1;
            _signInManager = signInManager;
            _webHostEnvironment = webHostEnvironment;
        }
        [HttpGet]
        public IActionResult Register()
        {

            return View();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);


            }


            var user = _mapper.Map<ApplicationUser>(model);
            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, SystemRoles.User.ToString());
                await _signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToAction("Index", "Home");
            }
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> Login()
        {
            var loginvm = new LoginViewModel()
            {
                Schemes = await _signInManager.GetExternalAuthenticationSchemesAsync(),
            };
            return View(loginvm);
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            model.Schemes = await _signInManager.GetExternalAuthenticationSchemesAsync();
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

        public IActionResult LoginExternal(string provider, string returnUrl = "")
        {
            var redirectUrl = Url.Action("ExternalLoginCallback", "Account", new { ReturnUrl = returnUrl });
            var properities = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
            return new ChallengeResult(provider, properities);
        }
        public async Task<IActionResult> ExternalLoginCallback(string returnUrl = "", string remoteError = "")
        {
            var loginvm = new LoginViewModel()
            {
                Schemes = await _signInManager.GetExternalAuthenticationSchemesAsync(),
            };
            if (!string.IsNullOrEmpty(remoteError))
            {
                ModelState.AddModelError("", $"Error In External Provider {remoteError}");
                return View("Login", loginvm);
            }
            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {
                ModelState.AddModelError("", $"Error In External Provider {remoteError}");
                return View("Login", loginvm);
            }
            var signInResult = await _signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, false, true);
            if (signInResult.Succeeded)
            {
                return RedirectToAction("Index", "Home");
            }
            else
            {
                var email = info.Principal.FindFirstValue(ClaimTypes.Email);
                if (!string.IsNullOrEmpty(email))
                {
                    var user = await _userManager.FindByEmailAsync(email);
                    if (user == null)
                    {
                        user = new ApplicationUser()
                        {
                            UserName = email.Split("@")[0],
                            Email = email,
                            EmailConfirmed = true,
                            CreatedAt = DateTime.UtcNow
                        };
                        await _userManager.CreateAsync(user);
                        await _userManager.AddToRoleAsync(user, SystemRoles.User.ToString());
                    }
                    await _signInManager.SignInAsync(user, false);
                    return RedirectToAction("Index", "Home");
                }

            }
            ModelState.AddModelError("", $"something error");
            return View("Login", loginvm);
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
        public async Task<IActionResult> Profile()
        {
            var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            var user = await _context.Users
                                    .Include(u => u.Posts)
                                    .Include(u => u.Followers)
                                    .Include(u => u.Following)
                                    .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                return NotFound();
            var vm = _mapper.Map<ProfileViewModel>(user);

            return View(vm);
        }

        [HttpGet]

        public async Task<IActionResult> EditProfile()
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null)
                return NotFound();
            var user = await _userManager.FindByIdAsync(userId);
            return View(_mapper.Map<EditProfileViewModel>(user));
        }
        [HttpPost]
        public async Task<IActionResult> EditProfile(EditProfileViewModel profile)
        {
            if (!ModelState.IsValid)
                return View(profile);

            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrWhiteSpace(userId))
                return Challenge();

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return NotFound();

            user.FullName = profile.FullName;
            user.Bio = profile.Bio;
            user.Gender = profile.Gender;

            if (profile.ProfileImage != null)
            {
                var imageUrl = await _mediaService.UploadAsync(
                    profile.ProfileImage,
                    "profiles");

                if (string.IsNullOrWhiteSpace(imageUrl))
                {
                    ModelState.AddModelError(nameof(profile.ProfileImage), "Failed to upload image");
                    return View(profile);
                }

                if (!string.IsNullOrWhiteSpace(user.ProfilePictureUrl))
                {
                    _mediaService.Delete(user.ProfilePictureUrl);
                }

                user.ProfilePictureUrl = imageUrl;
            }

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);

                return View(profile);
            }

            return RedirectToAction("Profile", "Account");
        }

    }
}