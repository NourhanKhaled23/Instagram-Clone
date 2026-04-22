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
            Mode = "payment",
            CustomerEmail = userEmail,
            SuccessUrl = successUrl,
            CancelUrl = cancelUrl,
            LineItems =
            [
                new SessionLineItemOptions
            {
                Quantity  = 1,
                PriceData = new SessionLineItemPriceDataOptions
                {
                    Currency    = "usd",
                    UnitAmount  = 99,
                    ProductData = new SessionLineItemPriceDataProductDataOptions
                    {
                        Name        = "Account Verification",
                        Description = "Get your verified badge ✅"
                    }
                }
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
            _settings.WebhookSecret);
    }
}