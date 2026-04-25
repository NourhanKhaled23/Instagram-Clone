using InstagramClone;
using Microsoft.Extensions.Options;
using Stripe;
using Stripe.Checkout;

public class StripeService
{
    private readonly StripeSettings _settings;

    public StripeService(IOptions<StripeSettings> settings)
    {
        _settings = settings.Value;
    }

    public async Task<string> CreateVerificationCheckoutAsync(
    string userEmail,
    string userId,      
    string successUrl,
    string cancelUrl)
    {
        var options = new SessionCreateOptions
        {
            Mode = "subscription",
            CustomerEmail = userEmail,
            SuccessUrl = successUrl + "?session_id={CHECKOUT_SESSION_ID}",
            CancelUrl = cancelUrl,
            LineItems =
            [

                new SessionLineItemOptions
                {
                    Price    = _settings.VerificationPriceId, // ← من الـ settings
                    Quantity = 1
                }
            ],
            Metadata = new Dictionary<string, string>
                {
                    { "userId", userId }  
                }
             };

        var service = new SessionService();
        var session = await service.CreateAsync(options);
        return session.Url;
    }
    public Event ConstructWebhookEvent(string payload, string signature)
    {
        return EventUtility.ConstructEvent(
            payload,
            signature,
            _settings.WebhookSecret,
            throwOnApiVersionMismatch: false
            );
    }
}