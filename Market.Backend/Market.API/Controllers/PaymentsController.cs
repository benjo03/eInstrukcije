using System.Text;
using Market.Application.Modules.Payments.Payments.Commands.CreateIntent;
using Market.Application.Modules.Payments.Payments.Commands.ProcessWebhook;
using Market.Application.Modules.Payments.Payments.Queries.GetConfig;
using Market.Application.Modules.Payments.Payments.Queries.GetEarningsSummary;
using Market.Application.Modules.Payments.Payments.Queries.GetStatus;
using Market.Application.Modules.Payments.Payments.Queries.ListEarnings;
using Market.Application.Modules.Payments.Payments.Queries.ListMy;
using Market.Application.Modules.Payments.Shared;

namespace Market.API.Controllers;

/// <summary>
/// Student payments, tutor earnings and the Stripe webhook. The student and the tutor are always taken from the token:
/// no route, query or body carries a person id (professor item 18).
/// </summary>
[ApiController]
[Route("[controller]")]
public class PaymentsController(ISender sender) : ControllerBase
{
    /// <summary>The Stripe publishable key for the Payment Element.</summary>
    [HttpGet("config")]
    [Authorize(Policy = AuthPolicies.Student)]
    public async Task<GetPaymentConfigQueryDto> GetConfig(CancellationToken ct)
    {
        return await sender.Send(new GetPaymentConfigQuery(), ct);
    }

    /// <summary>Creates (or reuses) the card payment of an Approved reservation of the logged-in student. The amount is calculated by the server.</summary>
    [HttpPost("reservations/{reservationId:int}/intent")]
    [Authorize(Policy = AuthPolicies.Student)]
    public async Task<CreatePaymentIntentCommandDto> CreateIntent(int reservationId, CancellationToken ct)
    {
        return await sender.Send(new CreatePaymentIntentCommand { ReservationId = reservationId }, ct);
    }

    /// <summary>The payment of one reservation of the logged-in student (polled until the webhook has finished).</summary>
    [HttpGet("reservations/{reservationId:int}")]
    [Authorize(Policy = AuthPolicies.Student)]
    public async Task<GetPaymentStatusQueryDto> GetStatus(int reservationId, CancellationToken ct)
    {
        return await sender.Send(new GetPaymentStatusQuery { ReservationId = reservationId }, ct);
    }

    /// <summary>The logged-in student's own payments.</summary>
    [HttpGet("me")]
    [Authorize(Policy = AuthPolicies.Student)]
    public async Task<PageResult<PaymentListItemDto>> ListMy([FromQuery] ListMyPaymentsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    /// <summary>The logged-in tutor's payments.</summary>
    [HttpGet("earnings")]
    [Authorize(Policy = AuthPolicies.Tutor)]
    public async Task<PageResult<PaymentListItemDto>> ListEarnings([FromQuery] ListMyEarningsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    /// <summary>Totals of the logged-in tutor's payments.</summary>
    [HttpGet("earnings/summary")]
    [Authorize(Policy = AuthPolicies.Tutor)]
    public async Task<GetEarningsSummaryQueryDto> GetEarningsSummary(CancellationToken ct)
    {
        return await sender.Send(new GetEarningsSummaryQuery(), ct);
    }

    /// <summary>
    /// Stripe webhook. Anonymous, but every request must carry a valid Stripe-Signature (checked with the webhook secret):
    /// the only way a payment becomes Succeeded, Failed or Refunded and a reservation becomes Paid (professor item 6).
    /// </summary>
    [HttpPost("webhook")]
    [AllowAnonymous]
    public async Task<IActionResult> Webhook(CancellationToken ct)
    {
        // The signature is computed over the exact bytes of the body, so it is read raw and passed on untouched.
        using var reader = new StreamReader(Request.Body, Encoding.UTF8);
        var payload = await reader.ReadToEndAsync(ct);

        await sender.Send(new ProcessStripeWebhookCommand
        {
            Payload = payload,
            Signature = Request.Headers["Stripe-Signature"].ToString()
        }, ct);

        return Ok();
    }
}
