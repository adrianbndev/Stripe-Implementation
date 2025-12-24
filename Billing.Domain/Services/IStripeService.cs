using Billing.Domain.Enums;

namespace Billing.Domain.Services;

public interface IStripeService
{
    Task<string> CreateCheckoutSessionAsync(Guid tenantId, string customerEmail, PlanType planType);
    Task<string> CreateStripeCustomerAsync(string email, string name);
    Task<string> CreateCustomerPortalSessionAsync(string stripeCustomerId);
}
