using AutoMapper;
using InstagramClone.ViewModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Security.Claims;

namespace InstagramClone.Controllers
{
    public class AccountController : Controller
    {
        private readonly Interfaces.IEmailSender _emailSender;
        private readonly IMediaService _mediaService;
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IBlockService _blockService;
        private readonly IUnitOfWork _unit;
        private readonly RoleManager<IdentityRole> roleManager;

        public AccountController(Interfaces.IEmailSender emailSender, IMediaService mediaService, ApplicationDbContext context, IMapper mapper, UserManager<ApplicationUser> userManager1, SignInManager<ApplicationUser> signInManager, IWebHostEnvironment webHostEnvironment, IBlockService blockService, IUnitOfWork unit, RoleManager<IdentityRole> _roleManager)
        {
            _emailSender = emailSender;
            _mediaService = mediaService;
            _context = context;
            _mapper = mapper;
            _userManager = userManager1;
            _signInManager = signInManager;
            _webHostEnvironment = webHostEnvironment;
            _blockService = blockService;
            _unit = unit;
            roleManager = _roleManager;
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
                bool isAdmin = User.IsInRole("Admin") || User.IsInRole("SuperAdmin");
                if (isAdmin)
                {
                    return RedirectToAction("Dashboard", "Admin");
                }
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
            bool isAdmin = false;
            if (signInResult.Succeeded)
            {
                isAdmin = User.IsInRole("Admin") || User.IsInRole("SuperAdmin");
                if (isAdmin)
                {
                    return RedirectToAction("Dashboard", "Admin");
                }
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
                    isAdmin = User.IsInRole("Admin") || User.IsInRole("SuperAdmin");
                    if (isAdmin)
                    {
                        return RedirectToAction("Dashboard", "Admin");
                    }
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
        [Route("Account/Profile/{username?}")]
        public async Task<IActionResult> Profile(string? username)
        {
            var currentUserId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            var targetUserName = string.IsNullOrWhiteSpace(username) ? User.Identity?.Name : username;

            if (string.IsNullOrWhiteSpace(targetUserName))
                return RedirectToAction("UserNotFound", "Error");

            var user = await _context.Users
                                    .Include(u => u.Posts)
                                        .ThenInclude(p => p.Likes)
                                    .Include(u => u.Posts)
                                        .ThenInclude(p => p.Comments)
                                    .Include(u => u.Followers)
                                    .Include(u => u.Following)
                                    .FirstOrDefaultAsync(u => u.UserName == targetUserName || u.Id == username);

            if (user == null)
                return RedirectToAction("UserNotFound", "Error", new { username = targetUserName });

            var vm = _mapper.Map<ProfileViewModel>(user);
            vm.UserId = user.Id;
            vm.IsPrivate = user.IsPrivate;
            vm.FollowersCount = user.Followers.Count;
            vm.FollowingCount = user.Following.Count;
            vm.PostsCount = user.Posts.Count;

            var isOwner = currentUserId == user.Id;

            if (!string.IsNullOrEmpty(currentUserId) && !isOwner)
            {
                vm.IsFollowingByCurrentUser = user.Followers.Any(f => f.FollowerId == currentUserId);
                vm.IsFollowedByCurrentUser = user.Following.Any(f => f.FollowingId == currentUserId);
                vm.HasPendingRequest = await _unit.FollowRequests
                    .AnyAsync(fr => fr.SenderId == currentUserId && fr.ReceiverId == user.Id);

                vm.IsBlockedByCurrentUser = await _blockService.IsBlockedAsync(currentUserId, user.Id);

                // For the "User unavailable" text, check specifically if the target user blocked the current user
                var blockedByList = await _context.Blocks.AnyAsync(b => b.BlockerId == user.Id && b.BlockedId == currentUserId);
                vm.HasBlockedCurrentUser = blockedByList;

                // Visitor Tracking
                var exist = await _unit.ProfileVisits.FirstOrDefaultAsync((p) => p.ProfileId == user.Id && p.VisitorId == currentUserId);
                if (exist == null && user.Id != currentUserId)
                {
                    await _unit.ProfileVisits.AddAsync(new ProfileVisit() { ProfileId = user.Id, VisitorId = currentUserId, VisitedAt = DateTime.UtcNow });
                    await _unit.CompleteAsync();
                }
            }

            var canViewPrivateContent = !user.IsPrivate || isOwner || vm.IsFollowingByCurrentUser;
            if (!canViewPrivateContent)
            {
                vm.Posts = [];
                vm.Reels = [];
            }

            return View("Profile", vm);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> MyProfile()
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            ViewBag.NumOfVisitors = await _unit.ProfileVisits.CountAsync(x => x.ProfileId == currentUserId);
            return await Profile(null);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> EditProfile()
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null)
                return NotFound();

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound();

            return View(_mapper.Map<EditProfileViewModel>(user));
        }
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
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

            if (await _userManager.IsInRoleAsync(user, "User"))
            {
                return RedirectToAction("MyProfile", "Account");
            }
            return RedirectToAction("Dashboard", "Admin");
        }
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> ChangePassword()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return NotFound();

            var hasPassword = await _userManager.HasPasswordAsync(user);
            ViewBag.HasPassword = hasPassword;
            return View();
        }


        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return NotFound();

            var hasPassword = await _userManager.HasPasswordAsync(user);
            ViewBag.HasPassword = hasPassword;

            if (hasPassword && string.IsNullOrEmpty(model.CurrentPassword))
            {
                ModelState.AddModelError(nameof(model.CurrentPassword), "Current password is required");
                return View(model);
            }

            IdentityResult result;
            if (hasPassword)
            {
                result = await _userManager.ChangePasswordAsync(
                user,
                model.CurrentPassword!,
                model.NewPassword
            );
            }
            else
                result = await _userManager.AddPasswordAsync(user, model.NewPassword);

            if (result.Succeeded)
            {
                await _signInManager.RefreshSignInAsync(user);
                bool isAdmin = User.IsInRole("Admin") || User.IsInRole("SuperAdmin");
                if (isAdmin)
                {
                    return RedirectToAction("Dashboard", "Admin");
                }
                return RedirectToAction("MyProfile");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
                return RedirectToAction("ForgotPasswordConfirmation");

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            var resetLink = Url.Action(
                "ResetPassword",
                "Account",
                new { token, email = model.Email },
                Request.Scheme
            );

            await _emailSender.SendEmailAsync(
                model.Email,
                "Reset Your Password - Instagram Clone",
                $@"<h2>Reset Your Password</h2>
           <p>Click the button below to reset your password:</p>
           <a href='{resetLink}' 
              style='background:#0095f6; color:white; padding:10px 20px; 
                     text-decoration:none; border-radius:5px;'>
               Reset Password
           </a>
           <p style='color:gray; font-size:12px; margin-top:20px;'>
               This link expires in 24 hours.
           </p>"
            );

            return RedirectToAction("ForgotPasswordConfirmation");
        }
        [HttpGet]
        public IActionResult ForgotPasswordConfirmation() => View();

        [HttpGet]
        public IActionResult ResetPassword(string token, string email)
        {
            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(email))
                return BadRequest("Invalid reset link");

            return View(new ResetPasswordViewModel
            {
                Token = token,
                Email = email
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
                return RedirectToAction("ResetPasswordConfirmation");

            var result = await _userManager.ResetPasswordAsync(
                user,
                model.Token,
                model.NewPassword
            );

            if (result.Succeeded)
                return RedirectToAction("ResetPasswordConfirmation");

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }

        [HttpGet]
        public IActionResult ResetPasswordConfirmation() => View();
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> BlockedUsers()
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Unauthorized();

            var blockedUsers = await _blockService.GetBlockedUsersAsync(userId);

            var vm = blockedUsers.Select(u => new BlockedUserViewModel
            {
                UserId = u.Id,
                UserName = u.UserName ?? "user",
                FullName = u.FullName,
                ProfilePictureUrl = u.ProfilePictureUrl
            }).ToList();

            return View(vm);
        }

        [HttpGet]
        public IActionResult SearchUsers(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return Json(Array.Empty<object>());

            var normalizedTerm = term.Trim();
            var userRoleId = roleManager.Roles.FirstOrDefault(r => r.Name == "User")?.Id;

            var users = _userManager.Users
                .Where(u => u.UserName != null && u.UserName.Contains(normalizedTerm))
                .Where(u => _context.UserRoles.Any(ur => ur.UserId == u.Id && ur.RoleId == userRoleId))
                .Take(10)
                .Select(u => new
                {
                    u.Id,
                    u.UserName,
                    u.FullName,
                    u.ProfilePictureUrl
                })
                .ToList();

            return Json(users);
        }
    }
}
