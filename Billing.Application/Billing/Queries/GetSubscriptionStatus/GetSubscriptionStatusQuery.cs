using Billing.Domain.Common;
using MediatR;

namespace Billing.Application.Billing.Queries.GetSubscriptionStatus;

public record GetSubscriptionStatusQuery(Guid TenantId) : IRequest<Result<SubscriptionStatusDto>>;
