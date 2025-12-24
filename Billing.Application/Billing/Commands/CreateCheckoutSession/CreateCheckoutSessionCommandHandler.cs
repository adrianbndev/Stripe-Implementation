using Billing.Domain.Repositories;
using Billing.Domain.Services;
using Billing.Domain.Common;
using MediatR;

namespace Billing.Application.Billing.Commands.CreateCheckoutSession;

public class CreateCheckoutSessionCommandHandler : IRequestHandler<CreateCheckoutSessionCommand, Result<string>>
{
    private readonly IStripeService _stripeService;
    private readonly ITenantRepository _tenantRepository;

    public CreateCheckoutSessionCommandHandler(IStripeService stripeService, ITenantRepository tenantRepository)
    {
        _stripeService = stripeService;
        _tenantRepository = tenantRepository;
    }

    public async Task<Result<string>> Handle(CreateCheckoutSessionCommand request, CancellationToken cancellationToken)
    {
        var tenant = await _tenantRepository.GetByIdAsync(request.TenantId);
        
        if (tenant == null)
        {
            return Result<string>.Failure(new Error("Tenant.NotFound", $"Tenant with ID {request.TenantId} was not found."));
        }

        if (string.IsNullOrEmpty(tenant.StripeCustomerId))
        {
            try 
            {
                var customerId = await _stripeService.CreateStripeCustomerAsync(tenant.Email, tenant.Name);
                tenant.StripeCustomerId = customerId;
                await _tenantRepository.UpdateAsync(tenant);
            }
            catch (Exception ex)
            {
                return Result<string>.Failure(new Error("Stripe.CustomerCreationFailed", ex.Message));
            }
        }

        try 
        {
            var url = await _stripeService.CreateCheckoutSessionAsync(tenant.Id, tenant.Email, request.PlanType);
            return Result<string>.Success(url);
        }
        catch (Exception ex)
        {
            return Result<string>.Failure(new Error("Stripe.SessionCreationFailed", ex.Message));
        }
    }
}
