using Billing.Domain.Enums;
using Billing.Domain.Repositories;

namespace Billing.Domain.Services;

public interface IBillingService
{
    Task<bool> HasActiveSubscription(Guid tenantId);
}

public class BillingService : IBillingService
{
    private readonly ISubscriptionRepository _subscriptionRepository;

    public BillingService(ISubscriptionRepository subscriptionRepository)
    {
        _subscriptionRepository = subscriptionRepository;
    }

    public async Task<bool> HasActiveSubscription(Guid tenantId)
    {
        var subscription = await _subscriptionRepository.GetByTenantIdAsync(tenantId);
        
        if (subscription == null) return false;

        return subscription.Status == SubscriptionStatus.Active || 
               subscription.Status == SubscriptionStatus.Trialing;
    }
}
