using Billing.Domain.Common;
using Billing.Domain.Repositories;
using MediatR;

namespace Billing.Application.Billing.Queries.GetSubscriptionStatus;

public class GetSubscriptionStatusQueryHandler : IRequestHandler<GetSubscriptionStatusQuery, Result<SubscriptionStatusDto>>
{
    private readonly ISubscriptionRepository _subscriptionRepository;

    public GetSubscriptionStatusQueryHandler(ISubscriptionRepository subscriptionRepository)
    {
        _subscriptionRepository = subscriptionRepository;
    }

    public async Task<Result<SubscriptionStatusDto>> Handle(GetSubscriptionStatusQuery request, CancellationToken cancellationToken)
    {
        var subscription = await _subscriptionRepository.GetByTenantIdAsync(request.TenantId);

        if (subscription == null)
        {
            return Result<SubscriptionStatusDto>.Failure(new Error("Subscription.NotFound", "No subscription found for this tenant."));
        }

        return Result<SubscriptionStatusDto>.Success(new SubscriptionStatusDto(
            subscription.TenantId,
            subscription.Status,
            subscription.PlanType,
            subscription.PeriodEnd,
            subscription.CancelAtPeriodEnd
        ));
    }
}
