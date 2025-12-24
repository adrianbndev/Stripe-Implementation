using Billing.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Billing.Infrastructure.Persistence;

public class BillingDbContext : DbContext
{
    public BillingDbContext(DbContextOptions<BillingDbContext> options) : base(options)
    {
    }

    public DbSet<Tenant> Tenants { get; set; } = null!;
    public DbSet<Subscription> Subscriptions { get; set; } = null!;
    public DbSet<BillingEvent> BillingEvents { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Tenant Configuration
        modelBuilder.Entity<Tenant>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Email).IsRequired();
            entity.HasIndex(e => e.StripeCustomerId).IsUnique();
        });

        // Subscription Configuration
        modelBuilder.Entity<Subscription>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.TenantId).IsUnique(); // One active subscription per tenant
            entity.HasIndex(e => e.StripeSubscriptionId).IsUnique();
            
            entity.HasOne(e => e.Tenant)
                .WithOne(e => e.Subscription)
                .HasForeignKey<Subscription>(e => e.TenantId);

            entity.Property(e => e.PlanType)
                .HasConversion<string>();

            entity.Property(e => e.Status)
                .HasConversion<string>();
        });

        // BillingEvent Configuration
        modelBuilder.Entity<BillingEvent>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.StripeEventId).IsUnique(); // Idempotency
        });
    }
}
