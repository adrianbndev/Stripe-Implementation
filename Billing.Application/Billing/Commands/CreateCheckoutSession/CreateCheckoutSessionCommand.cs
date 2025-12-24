using Billing.Domain.Common;
using Billing.Domain.Enums;
using MediatR;

namespace Billing.Application.Billing.Commands.CreateCheckoutSession;

public record CreateCheckoutSessionCommand(Guid TenantId, PlanType PlanType) : IRequest<Result<string>>;
