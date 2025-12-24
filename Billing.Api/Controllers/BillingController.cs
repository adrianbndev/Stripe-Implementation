using Billing.Application.Billing.Commands.CreateCheckoutSession;
using Billing.Application.Billing.Commands.CreatePortalSession;
using Billing.Application.Billing.Commands.HandleStripeWebhook;
using Billing.Application.Billing.Queries.GetSubscriptionStatus;
using Billing.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Billing.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BillingController : ControllerBase
{
    private readonly IMediator _mediator;

    public BillingController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("checkout")]
    public async Task<IActionResult> CreateCheckoutSession([FromBody] CreateCheckoutSessionCommand command)
    {
        var result = await _mediator.Send(command);
        
        if (result.IsFailure)
        {
            return result.Error.Code switch
            {
                "Tenant.NotFound" => NotFound(result.Error),
                _ => BadRequest(result.Error)
            };
        }

        return Ok(new { url = result.Value });
    }

    [HttpPost("portal")]
    public async Task<IActionResult> CreatePortalSession([FromBody] CreatePortalSessionCommand command)
    {
        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            return result.Error.Code switch
            {
                "Tenant.NotFound" => NotFound(result.Error),
                _ => BadRequest(result.Error)
            };
        }

        return Ok(new { url = result.Value });
    }

    [HttpGet("{tenantId}/status")]
    public async Task<IActionResult> GetStatus(Guid tenantId)
    {
        var result = await _mediator.Send(new GetSubscriptionStatusQuery(tenantId));

        if (result.IsFailure)
        {
            return result.Error.Code switch
            {
                "Subscription.NotFound" => NotFound(result.Error),
                _ => BadRequest(result.Error)
            };
        }

        return Ok(result.Value);
    }



    [HttpPost("webhook")]
    public async Task<IActionResult> Webhook()
    {
        var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
        var signature = Request.Headers["Stripe-Signature"];
        
        if (string.IsNullOrEmpty(signature))
        {
            return BadRequest("Missing Stripe-Signature header");
        }

        var result = await _mediator.Send(new HandleStripeWebhookCommand(json, signature!));

        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok();
    }
}
