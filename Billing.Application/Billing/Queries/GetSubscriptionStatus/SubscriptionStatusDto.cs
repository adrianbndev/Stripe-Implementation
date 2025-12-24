using Billing.Domain.Enums;

namespace Billing.Application.Billing.Queries.GetSubscriptionStatus;

public record SubscriptionStatusDto(
    Guid TenantId,
    SubscriptionStatus Status,
    PlanType PlanType,
    DateTime? PeriodEnd,
    bool CancelAtPeriodEnd
);
