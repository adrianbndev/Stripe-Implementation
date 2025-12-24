using Billing.Domain.Common;
using MediatR;

namespace Billing.Application.Billing.Commands.HandleStripeWebhook;

public record HandleStripeWebhookCommand(string Json, string Signature) : IRequest<Result>;
