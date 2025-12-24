using Billing.Domain.Services;
using Billing.Domain.Enums;
using Microsoft.Extensions.Configuration;
using Stripe;
using Stripe.Checkout;

namespace Billing.Domain.Services;

public class StripeService : IStripeService
{
    private readonly IConfiguration _configuration;

    public StripeService(IConfiguration configuration)
    {
        _configuration = configuration;
        StripeConfiguration.ApiKey = _configuration["Stripe:SecretKey"];
    }

    public async Task<string> CreateStripeCustomerAsync(string email, string name)
    {
        var options = new CustomerCreateOptions
        {
            Email = email,
            Name = name,
        };
        var service = new CustomerService();
        var customer = await service.CreateAsync(options);
        return customer.Id;
    }

    public async Task<string> CreateCheckoutSessionAsync(Guid tenantId, string customerEmail, PlanType planType)
    {
        var priceId = GetPriceId(planType);
        
        var options = new SessionCreateOptions
        {
            SuccessUrl = _configuration["Stripe:SuccessUrl"],
            CancelUrl = _configuration["Stripe:CancelUrl"],
            PaymentMethodTypes = new List<string> { "card" },
            Mode = "subscription",
            CustomerEmail = customerEmail,
            LineItems = new List<SessionLineItemOptions>
            {
                new SessionLineItemOptions
                {
                    Price = priceId,
                    Quantity = 1,
                },
            },
            Metadata = new Dictionary<string, string>
            {
                { "TenantId", tenantId.ToString() }
            }
        };

        var service = new SessionService();
        var session = await service.CreateAsync(options);
        return session.Url;
    }

    public async Task<string> CreateCustomerPortalSessionAsync(string stripeCustomerId)
    {
        var options = new Stripe.BillingPortal.SessionCreateOptions
        {
            Customer = stripeCustomerId,
            ReturnUrl = _configuration["Stripe:SuccessUrl"] // Or a specific settings URL
        };

        var service = new Stripe.BillingPortal.SessionService();
        var session = await service.CreateAsync(options);
        return session.Url;
    }


    private string GetPriceId(PlanType planType)
    {
        return planType switch
        {
            PlanType.Basic => _configuration["Stripe:PriceIdBasic"] ?? throw new Exception("PriceIdBasic not configured"),
            PlanType.Premium => _configuration["Stripe:PriceIdPremium"] ?? throw new Exception("PriceIdPremium not configured"),
            _ => throw new ArgumentException("Invalid plan type for checkout", nameof(planType))
        };
    }
}
