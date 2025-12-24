using Billing.Domain.Common;
using Billing.Domain.Repositories;
using Billing.Domain.Services;
using MediatR;

namespace Billing.Application.Billing.Commands.CreatePortalSession;

public class CreatePortalSessionCommandHandler : IRequestHandler<CreatePortalSessionCommand, Result<string>>
{
    private readonly IStripeService _stripeService;
    private readonly ITenantRepository _tenantRepository;

    public CreatePortalSessionCommandHandler(IStripeService stripeService, ITenantRepository tenantRepository)
    {
        _stripeService = stripeService;
        _tenantRepository = tenantRepository;
    }

    public async Task<Result<string>> Handle(CreatePortalSessionCommand request, CancellationToken cancellationToken)
    {
        var tenant = await _tenantRepository.GetByIdAsync(request.TenantId);
        
        if (tenant == null)
        {
            return Result<string>.Failure(new Error("Tenant.NotFound", $"Tenant with ID {request.TenantId} was not found."));
        }

        if (string.IsNullOrEmpty(tenant.StripeCustomerId))
        {
            return Result<string>.Failure(new Error("Stripe.NoCustomer", "Tenant does not have an associated Stripe Customer."));
        }

        try 
        {
            var url = await _stripeService.CreateCustomerPortalSessionAsync(tenant.StripeCustomerId);
            return Result<string>.Success(url);
        }
        catch (Exception ex)
        {
            return Result<string>.Failure(new Error("Stripe.PortalSessionFailed", ex.Message));
        }
    }
}
