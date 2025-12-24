using Billing.Domain.Repositories;
using Billing.Domain.Common;
using Billing.Domain.Enums;
using MediatR;
using Microsoft.Extensions.Configuration;
using Stripe;

namespace Billing.Application.Billing.Commands.HandleStripeWebhook;

public class HandleStripeWebhookCommandHandler : IRequestHandler<HandleStripeWebhookCommand, Result>
{
    private readonly ISubscriptionRepository _subscriptionRepository;
    private readonly IBillingEventRepository _billingEventRepository;
    private readonly IConfiguration _configuration;

    public HandleStripeWebhookCommandHandler(
        ISubscriptionRepository subscriptionRepository,
        IBillingEventRepository billingEventRepository,
        IConfiguration configuration)
    {
        _subscriptionRepository = subscriptionRepository;
        _billingEventRepository = billingEventRepository;
        _configuration = configuration;
    }

    public async Task<Result> Handle(HandleStripeWebhookCommand request, CancellationToken cancellationToken)
    {
        Event stripeEvent;
        try 
        {
            stripeEvent = EventUtility.ConstructEvent(
                request.Json,
                request.Signature,
                _configuration["Stripe:WebhookSecret"]
            );
        }
        catch (StripeException ex)
        {
            return Result.Failure(new Error("Stripe.WebhookError", ex.Message));
        }

        if (await _billingEventRepository.ExistsAsync(stripeEvent.Id))
        {
            return Result.Success();
        }

        switch (stripeEvent.Type)
        {
            case "checkout.session.completed":
                await HandleCheckoutSessionCompleted(stripeEvent);
                break;
            case "customer.subscription.updated":
                await HandleSubscriptionUpdated(stripeEvent);
                break;
            case "customer.subscription.deleted":
                await HandleSubscriptionDeleted(stripeEvent);
                break;
        }

        await _billingEventRepository.AddAsync(new global::Billing.Domain.Entities.BillingEvent
        {
            Id = Guid.NewGuid(),
            StripeEventId = stripeEvent.Id,
            EventType = stripeEvent.Type,
            ProcessedAt = DateTime.UtcNow,
            RawData = request.Json
        });

        return Result.Success();
    }

    private async Task HandleCheckoutSessionCompleted(Event stripeEvent)
    {
        var session = stripeEvent.Data.Object as Stripe.Checkout.Session;
        if (session == null) throw new InvalidOperationException("Webhook event data is not a Checkout Session.");
        
        if (session.Metadata == null || !session.Metadata.TryGetValue("TenantId", out var tenantIdStr))
        {
             // Log error or handle missing metadata
             return;
        }

        var tenantId = Guid.Parse(tenantIdStr);
        var subscriptionId = session.SubscriptionId;

        var service = new SubscriptionService();
        var stripeSubscription = await service.GetAsync(subscriptionId);

        var subscription = await _subscriptionRepository.GetByTenantIdAsync(tenantId);
        if (subscription == null)
        {
            subscription = new global::Billing.Domain.Entities.Subscription
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                StripeSubscriptionId = subscriptionId,
                Status = MapStatus(stripeSubscription.Status),
                PlanType = MapPriceToPlan(stripeSubscription.Items.Data[0].Price.Id),
                PeriodEnd = stripeSubscription.Items.Data[0].CurrentPeriodEnd,
                CancelAtPeriodEnd = stripeSubscription.CancelAtPeriodEnd
            };
            await _subscriptionRepository.AddAsync(subscription);
        }
        else
        {
            subscription.StripeSubscriptionId = subscriptionId;
            subscription.Status = MapStatus(stripeSubscription.Status);
            subscription.PlanType = MapPriceToPlan(stripeSubscription.Items.Data[0].Price.Id);
            subscription.PeriodEnd = stripeSubscription.Items.Data[0].CurrentPeriodEnd;
            subscription.CancelAtPeriodEnd = stripeSubscription.CancelAtPeriodEnd;
            await _subscriptionRepository.UpdateAsync(subscription);
        }
    }

    private async Task HandleSubscriptionUpdated(Event stripeEvent)
    {
        var stripeSubscription = stripeEvent.Data.Object as Stripe.Subscription;
        if (stripeSubscription == null) return;

        var subscription = await _subscriptionRepository.GetByStripeSubscriptionIdAsync(stripeSubscription.Id);
        if (subscription != null)
        {
            subscription.Status = MapStatus(stripeSubscription.Status);
            subscription.PlanType = MapPriceToPlan(stripeSubscription.Items.Data[0].Price.Id);
            subscription.PeriodEnd = stripeSubscription.Items.Data[0].CurrentPeriodEnd;
            subscription.CancelAtPeriodEnd = stripeSubscription.CancelAtPeriodEnd;
            await _subscriptionRepository.UpdateAsync(subscription);
        }
    }

    private async Task HandleSubscriptionDeleted(Event stripeEvent)
    {
        var stripeSubscription = stripeEvent.Data.Object as Stripe.Subscription;
        if (stripeSubscription == null) return;

        var subscription = await _subscriptionRepository.GetByStripeSubscriptionIdAsync(stripeSubscription.Id);
        if (subscription != null)
        {
            subscription.Status = SubscriptionStatus.Canceled;
            await _subscriptionRepository.UpdateAsync(subscription);
        }
    }

    private SubscriptionStatus MapStatus(string status)
    {
        return status switch
        {
            "active" => SubscriptionStatus.Active,
            "past_due" => SubscriptionStatus.PastDue,
            "canceled" => SubscriptionStatus.Canceled,
            "unpaid" => SubscriptionStatus.Unpaid,
            "incomplete" => SubscriptionStatus.Incomplete,
            "incomplete_expired" => SubscriptionStatus.IncompleteExpired,
            "trialing" => SubscriptionStatus.Trialing,
            "paused" => SubscriptionStatus.Paused,
            _ => SubscriptionStatus.Incomplete
        };
    }

    private PlanType MapPriceToPlan(string priceId)
    {
        if (priceId == _configuration["Stripe:PriceIdBasic"]) return PlanType.Basic;
        if (priceId == _configuration["Stripe:PriceIdPremium"]) return PlanType.Premium;
        return PlanType.Free;
    }
}
