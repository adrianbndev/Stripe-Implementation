using Billing.Domain.Repositories;
using Billing.Domain.Entities;
using Billing.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Billing.Infrastructure.Repositories;

public class BillingEventRepository : IBillingEventRepository
{
    private readonly BillingDbContext _context;

    public BillingEventRepository(BillingDbContext context)
    {
        _context = context;
    }

    public async Task<bool> ExistsAsync(string stripeEventId)
    {
        return await _context.BillingEvents
            .AnyAsync(e => e.StripeEventId == stripeEventId);
    }

    public async Task AddAsync(BillingEvent billingEvent)
    {
        await _context.BillingEvents.AddAsync(billingEvent);
        await _context.SaveChangesAsync();
    }
}
