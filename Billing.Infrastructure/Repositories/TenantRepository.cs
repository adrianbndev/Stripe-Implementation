using Billing.Domain.Repositories;
using Billing.Domain.Entities;
using Billing.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Billing.Infrastructure.Repositories;

public class TenantRepository : ITenantRepository
{
    private readonly BillingDbContext _context;

    public TenantRepository(BillingDbContext context)
    {
        _context = context;
    }

    public async Task<Tenant?> GetByIdAsync(Guid id)
    {
        return await _context.Tenants
            .Include(t => t.Subscription)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<Tenant?> GetByStripeCustomerIdAsync(string stripeCustomerId)
    {
        return await _context.Tenants
            .Include(t => t.Subscription)
            .FirstOrDefaultAsync(t => t.StripeCustomerId == stripeCustomerId);
    }

    public async Task AddAsync(Tenant tenant)
    {
        await _context.Tenants.AddAsync(tenant);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Tenant tenant)
    {
        _context.Tenants.Update(tenant);
        await _context.SaveChangesAsync();
    }
}
