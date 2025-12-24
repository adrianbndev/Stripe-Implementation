namespace Billing.Domain.Entities;

public class Tenant
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? StripeCustomerId { get; set; }
    
    // Navigation property
    public Subscription? Subscription { get; set; }
}
