using Billing.Domain.Enums;

namespace Billing.Domain.Entities;

public class Subscription
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string? StripeSubscriptionId { get; set; }
    public PlanType PlanType { get; set; }
    public SubscriptionStatus Status { get; set; }
    public DateTime? PeriodEnd { get; set; }
    public bool CancelAtPeriodEnd { get; set; }

    // Navigation property
    public Tenant Tenant { get; set; } = null!;
}
