using Billing.Domain.Entities;

namespace Billing.Domain.Repositories;

public interface ITenantRepository
{
    Task<Tenant?> GetByIdAsync(Guid id);
    Task<Tenant?> GetByStripeCustomerIdAsync(string stripeCustomerId);
    Task AddAsync(Tenant tenant);
    Task UpdateAsync(Tenant tenant);
}
