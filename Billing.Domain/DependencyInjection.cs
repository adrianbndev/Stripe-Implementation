using Billing.Domain.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Billing.Domain;

public static class DependencyInjection
{
    public static IServiceCollection AddDomain(this IServiceCollection services)
    {
        services.AddScoped<IStripeService, StripeService>();
        services.AddScoped<IBillingService, BillingService>();

        return services;
    }
}
