using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Stripe;

[Authorize]
public class VerificationController : Controller
{
    private readonly StripeService _stripeService;
    private readonly UserManager<ApplicationUser> _userManager;

    public VerificationController(
        StripeService stripeService,
        UserManager<ApplicationUser> userManager)
    {
        _stripeService = stripeService;
        _userManager = userManager;
    }

    // ── Verification page ─────────────────────────────
    public IActionResult Index() => View();

    // ── User clicked "Get Verified" ───────────────────
    [HttpPost]
    public async Task<IActionResult> Checkout()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return RedirectToAction("Login", "Account");

        if (user.IsVerified)
            return RedirectToAction("Index", "Home");

        var successUrl = Url.Action("Success", "Verification", null, Request.Scheme)!;
        var cancelUrl = Url.Action("Index", "Verification", null, Request.Scheme)!;

        var checkoutUrl = await _stripeService.CreateVerificationCheckoutAsync(
            user.Email!,
            user.Id,
            successUrl,
            cancelUrl);

        return Redirect(checkoutUrl);
    }

    // ── Stripe redirects user here after payment ──────
    public async Task<IActionResult> Success()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user != null)
        {
            user.IsVerified = true;
            await _userManager.UpdateAsync(user);
        }
        return View();
    }

    // ── Webhook: Stripe calls this directly ───────────
    [AllowAnonymous]
    [HttpPost("/stripe/webhook")]
    public async Task<IActionResult> Webhook()
    {
        var payload = await new StreamReader(Request.Body).ReadToEndAsync();
        var signature = Request.Headers["Stripe-Signature"];

        Event stripeEvent;
        try
        {
            stripeEvent = _stripeService.ConstructWebhookEvent(payload, signature!);
        }
        catch (StripeException)
        {
            return BadRequest("Invalid signature");
        }

        if (stripeEvent.Type == "checkout.session.completed")
        {
            var session = stripeEvent.Data.Object as Stripe.Checkout.Session;

            if (session?.Metadata.TryGetValue("userId", out var userId) == true)
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user != null)
                {
                    user.IsVerified = true;
                    await _userManager.UpdateAsync(user);
                }
            }
        }

        return Ok();
    }
}