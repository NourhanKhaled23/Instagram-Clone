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
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        return View(user);
    }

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

    // ── Success page ──────────────────────────────────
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

    [HttpPost]
    public async Task<IActionResult> Cancel()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return RedirectToAction("Login", "Account");

        if (!string.IsNullOrEmpty(user.StripeSubscriptionId))
        {
            var subscriptionService = new SubscriptionService();
            var subscription = await subscriptionService.GetAsync(
                user.StripeSubscriptionId);

            var invoiceService = new InvoiceService();
            var invoice = await invoiceService.GetAsync(
                subscription.LatestInvoiceId,
                new InvoiceGetOptions
                {
                    Expand = ["payments"]
                });

            // جيب الـ PaymentIntent من الـ Payments
            var payment = invoice.Payments?.Data?.FirstOrDefault();
            if (payment != null)
            {
                var refundService = new RefundService();
                await refundService.CreateAsync(new RefundCreateOptions
                {
                    PaymentIntent = payment.Payment.PaymentIntentId,
                });
            }

            await subscriptionService.CancelAsync(user.StripeSubscriptionId);
        }

        return RedirectToAction("Index", "Home");
    }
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

        switch (stripeEvent.Type)
        {
            case "checkout.session.completed":
                var session = stripeEvent.Data.Object as Stripe.Checkout.Session;
                if (session?.Metadata.TryGetValue("userId", out var userId) == true)
                {
                    var user = await _userManager.FindByIdAsync(userId);
                    if (user != null)
                    {
                        user.IsVerified = true;
                        user.StripeSubscriptionId = session.SubscriptionId; // ← مهم
                        await _userManager.UpdateAsync(user);
                    }
                }
                break;

            case "customer.subscription.deleted":
                var subscription = stripeEvent.Data.Object as Subscription;
                if (subscription != null)
                {
                    var user = _userManager.Users
                        .FirstOrDefault(u => u.StripeSubscriptionId == subscription.Id);
                    if (user != null)
                    {
                        user.IsVerified = false;
                        user.StripeSubscriptionId = null;
                        await _userManager.UpdateAsync(user);
                    }
                }
                break;
        }

        return Ok();
    }
}