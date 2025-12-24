using Billing.Domain.Common;
using MediatR;

namespace Billing.Application.Billing.Commands.CreatePortalSession;

public record CreatePortalSessionCommand(Guid TenantId) : IRequest<Result<string>>;
