using AutoMapper;
using System.Security.Claims;

namespace InstagramClone.Controllers;

public class AccountController(
    IEmailSender emailSender,
    IMediaService mediaService,
    ApplicationDbContext context,
    IMapper mapper,
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    IBlockService blockService,
    IUnitOfWork unit,
    RoleManager<IdentityRole> roleManager)
    : Controller
{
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


        var user = mapper.Map<ApplicationUser>(model);
        var result = await userManager.CreateAsync(user, model.Password);

        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, nameof(SystemRoles.User));
            await signInManager.SignInAsync(user, isPersistent: false);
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
            Schemes = await signInManager.GetExternalAuthenticationSchemesAsync(),
        };
        return View(loginvm);
    }

    [HttpPost]
    [AutoValidateAntiforgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        model.Schemes = await signInManager.GetExternalAuthenticationSchemesAsync();
        if (!ModelState.IsValid)
            return View(model);
        var user = await userManager.FindByEmailAsync(model.Email);
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Invalid email or password");
            return View(model);
        }

        var result = await signInManager.PasswordSignInAsync(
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
        var properities = signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
        return new ChallengeResult(provider, properities);
    }

    public async Task<IActionResult> ExternalLoginCallback(string returnUrl = "", string remoteError = "")
    {
        var loginvm = new LoginViewModel()
        {
            Schemes = await signInManager.GetExternalAuthenticationSchemesAsync(),
        };
        if (!string.IsNullOrEmpty(remoteError))
        {
            ModelState.AddModelError("", $"Error In External Provider {remoteError}");
            return View("Login", loginvm);
        }

        var info = await signInManager.GetExternalLoginInfoAsync();
        if (info == null)
        {
            ModelState.AddModelError("", $"Error In External Provider {remoteError}");
            return View("Login", loginvm);
        }

        var signInResult =
            await signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, false, true);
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
                var user = await userManager.FindByEmailAsync(email);
                if (user == null)
                {
                    user = new ApplicationUser()
                    {
                        UserName = email.Split("@")[0],
                        Email = email,
                        EmailConfirmed = true,
                        CreatedAt = DateTime.UtcNow
                    };
                    await userManager.CreateAsync(user);
                    await userManager.AddToRoleAsync(user, nameof(SystemRoles.User));
                }

                await signInManager.SignInAsync(user, false);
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
        await signInManager.SignOutAsync();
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

        var user = await context.Users
            .Include(u => u.Posts)
            .ThenInclude(p => p.Likes)
            .Include(u => u.Posts)
            .ThenInclude(p => p.Comments)
            .Include(u => u.Followers)
            .Include(u => u.Following)
            .FirstOrDefaultAsync(u => u.UserName == targetUserName || u.Id == username);

        if (user == null)
            return RedirectToAction("UserNotFound", "Error", new { username = targetUserName });

        var vm = mapper.Map<ProfileViewModel>(user);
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
            vm.HasPendingRequest = await unit.FollowRequests
                .AnyAsync(fr => fr.SenderId == currentUserId && fr.ReceiverId == user.Id);

            vm.IsBlockedByCurrentUser = await blockService.IsBlockedAsync(currentUserId, user.Id);

            // For the "User unavailable" text, check specifically if the target user blocked the current user
            var blockedByList =
                await context.Blocks.AnyAsync(b => b.BlockerId == user.Id && b.BlockedId == currentUserId);
            vm.HasBlockedCurrentUser = blockedByList;

            // Visitor Tracking
            var exist = await unit.ProfileVisits.FirstOrDefaultAsync((p) =>
                p.ProfileId == user.Id && p.VisitorId == currentUserId);

            if (exist == null && user.Id != currentUserId)
            {
                await unit.ProfileVisits.AddAsync(new ProfileVisit()
                    { ProfileId = user.Id, VisitorId = currentUserId, VisitedAt = DateTime.UtcNow });
                await unit.CompleteAsync();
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
        ViewBag.NumOfVisitors = await unit.ProfileVisits.CountAsync(x => x.ProfileId == currentUserId);
        return await Profile(null);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> EditProfile()
    {
        var userId = userManager.GetUserId(User);
        if (userId == null)
            return NotFound();

        var user = await userManager.FindByIdAsync(userId);
        if (user == null)
            return NotFound();

        return View(mapper.Map<EditProfileViewModel>(user));
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditProfile(EditProfileViewModel profile)
    {
        if (!ModelState.IsValid)
            return View(profile);

        var userId = userManager.GetUserId(User);

        if (string.IsNullOrWhiteSpace(userId))
            return Challenge();

        var user = await userManager.FindByIdAsync(userId);

        if (user == null)
            return NotFound();

        user.FullName = profile.FullName;
        user.Bio = profile.Bio;
        user.Gender = profile.Gender;

        if (profile.ProfileImage != null)
        {
            var imageUrl = await mediaService.UploadAsync(
                profile.ProfileImage,
                "profiles");

            if (string.IsNullOrWhiteSpace(imageUrl))
            {
                ModelState.AddModelError(nameof(profile.ProfileImage), "Failed to upload image");
                return View(profile);
            }

            if (!string.IsNullOrWhiteSpace(user.ProfilePictureUrl))
            {
                mediaService.Delete(user.ProfilePictureUrl);
            }

            user.ProfilePictureUrl = imageUrl;
        }

        var result = await userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(profile);
        }

        if (await userManager.IsInRoleAsync(user, "User"))
        {
            return RedirectToAction("MyProfile", "Account");
        }

        return RedirectToAction("Dashboard", "Admin");
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> ChangePassword()
    {
        var user = await userManager.GetUserAsync(User);
        if (user == null)
            return NotFound();

        var hasPassword = await userManager.HasPasswordAsync(user);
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

        var user = await userManager.GetUserAsync(User);
        if (user == null)
            return NotFound();

        var hasPassword = await userManager.HasPasswordAsync(user);
        ViewBag.HasPassword = hasPassword;

        if (hasPassword && string.IsNullOrEmpty(model.CurrentPassword))
        {
            ModelState.AddModelError(nameof(model.CurrentPassword), "Current password is required");
            return View(model);
        }

        IdentityResult result;
        if (hasPassword)
        {
            result = await userManager.ChangePasswordAsync(
                user,
                model.CurrentPassword!,
                model.NewPassword
            );
        }
        else
            result = await userManager.AddPasswordAsync(user, model.NewPassword);

        if (result.Succeeded)
        {
            await signInManager.RefreshSignInAsync(user);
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

        var user = await userManager.FindByEmailAsync(model.Email);
        if (user == null)
            return RedirectToAction("ForgotPasswordConfirmation");

        var token = await userManager.GeneratePasswordResetTokenAsync(user);

        var resetLink = Url.Action(
            "ResetPassword",
            "Account",
            new { token, email = model.Email },
            Request.Scheme
        );

        await emailSender.SendEmailAsync(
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

        var user = await userManager.FindByEmailAsync(model.Email);
        if (user == null)
            return RedirectToAction("ResetPasswordConfirmation");

        var result = await userManager.ResetPasswordAsync(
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
        var userId = userManager.GetUserId(User);
        if (userId == null) return Unauthorized();

        var blockedUsers = await blockService.GetBlockedUsersAsync(userId);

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

        var users = userManager.Users
            .Where(u => u.UserName != null && u.UserName.Contains(normalizedTerm))
            .Where(u => context.UserRoles.Any(ur => ur.UserId == u.Id && ur.RoleId == userRoleId))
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


    [HttpGet]
    [Route("Account/{username}/followers")]
    public async Task<IActionResult> Followers(string username)
    {
        var user = await context.Users
            .FirstOrDefaultAsync(u => u.UserName == username);

        if (user == null)
            return NotFound();

        var followers = await context.Follows
            .Where(f => f.FollowingId == user.Id)
            .Select(f => new UserListItemViewModel
            {
                Id = f.Follower.Id,
                UserName = f.Follower.UserName!,
                FullName = f.Follower.FullName,
                ProfilePictureUrl = f.Follower.ProfilePictureUrl
            })
            .AsNoTracking()
            .ToListAsync();

        ViewBag.Title = $"{username} followers";
        return View("UserList", followers);
    }

    [HttpGet]
    [Route("Account/{username}/following")]
    public async Task<IActionResult> Following(string username)
    {
        var user = await context.Users
            .FirstOrDefaultAsync(u => u.UserName == username);

        if (user == null)
            return NotFound();

        var following = await context.Follows
            .Where(f => f.FollowerId == user.Id)
            .Select(f => new UserListItemViewModel
            {
                Id = f.Following.Id,
                UserName = f.Following.UserName!,
                FullName = f.Following.FullName,
                ProfilePictureUrl = f.Following.ProfilePictureUrl
            })
            .AsNoTracking()
            .ToListAsync();

        ViewBag.Title = $"{username} following";
        return View("UserList", following);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TogglePrivacy()
    {
        var userId = userManager.GetUserId(User);

        if (userId == null)
            return Unauthorized();

        var user = await userManager.FindByIdAsync(userId);

        if (user == null)
            return NotFound();

        user.IsPrivate = !user.IsPrivate;

        await userManager.UpdateAsync(user);

        return Json(new { isPrivate = user.IsPrivate });
    }
}