using Billing.Domain.Entities;

namespace Billing.Domain.Repositories;

public interface IBillingEventRepository
{
    Task<bool> ExistsAsync(string stripeEventId);
    Task AddAsync(BillingEvent billingEvent);
}
