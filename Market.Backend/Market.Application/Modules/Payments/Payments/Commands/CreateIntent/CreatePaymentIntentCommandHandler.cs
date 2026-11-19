using Market.Application.Common.Time;
using Market.Application.Modules.Payments.Shared;
using Market.Application.Modules.Scheduling.Reservations.Shared;
using Market.Domain.Entities.Payments;
using Market.Domain.Entities.Scheduling;
using Microsoft.Extensions.Logging;

namespace Market.Application.Modules.Payments.Payments.Commands.CreateIntent;

public sealed class CreatePaymentIntentCommandHandler(
    IAppDbContext ctx, IAppCurrentUser currentUser, SarajevoClock localClock, IPaymentGateway gateway,
    ILogger<CreatePaymentIntentCommandHandler> logger)
    : IRequestHandler<CreatePaymentIntentCommand, CreatePaymentIntentCommandDto>
{
    public async Task<CreatePaymentIntentCommandDto> Handle(CreatePaymentIntentCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketForbiddenException("User is not authenticated.");

        var reservation = await ctx.Reservations
            .Include(x => x.Student)
            .Include(x => x.Tutor)
            .Include(x => x.Lesson)
            .Include(x => x.Payment)
            .FirstOrDefaultAsync(x => x.Id == request.ReservationId, ct)
            ?? throw new MarketNotFoundException($"Reservation (ID={request.ReservationId}) was not found.");

        // Ownership (professor items 4 and 18): only the student of the reservation, found through the token.
        if (reservation.Student.UserId != userId)
            throw new MarketForbiddenException("This reservation does not belong to you.");

        if (reservation.Status == ReservationStatus.Paid)
            throw new MarketBusinessRuleException("payment.intent.alreadyPaid", "This reservation is already paid.");

        if (reservation.Status != ReservationStatus.Approved)
            throw new MarketBusinessRuleException("payment.intent.notApproved", "Only an approved reservation can be paid.");

        var lesson = reservation.Lesson;
        if (lesson.Status != LessonStatus.Scheduled || lesson.StartTime <= localClock.Now)
            throw new MarketBusinessRuleException("payment.intent.expired", "The lesson has already started or is no longer scheduled, so it cannot be paid.");

        // The payment row is created by the approve hook only (professor item 11); here it must already exist.
        var payment = reservation.Payment
            ?? throw new MarketNotFoundException($"The payment of reservation (ID={reservation.Id}) was not found.");

        if (payment.Status == ReservationPaymentStatus.Succeeded)
            throw new MarketBusinessRuleException("payment.intent.alreadyPaid", "This reservation is already paid. The confirmation is on its way.");

        if (payment.Status is ReservationPaymentStatus.Refunded or ReservationPaymentStatus.Cancelled)
            throw new MarketBusinessRuleException("payment.intent.notPayable", "This payment can no longer be paid.");

        // The amount is always calculated here, never taken from the client. If the tutor's rate changed since the approval,
        // the stored amount follows it.
        var price = ReservationPricing.Calculate(reservation.Tutor.HourlyRate, lesson.StartTime, lesson.EndTime);
        if (price.Amount < PaymentRules.MinAmount)
            throw new MarketBusinessRuleException("payment.intent.amountTooSmall",
                $"The amount ({price.Amount:0.00} {payment.Currency}) is below the minimum card payment of {PaymentRules.MinAmount:0.00}.");

        var amountMinor = PaymentRules.ToMinor(price.Amount);
        bool changed = payment.Amount != price.Amount;
        if (changed)
        {
            logger.LogInformation("Amount of payment {PaymentId} changed from {Old} to {New} since the approval.", payment.Id, payment.Amount, price.Amount);
            payment.Amount = price.Amount;
            payment.SystemFeeAmount = price.SystemFee;
            payment.TutorExpensesAmount = price.TutorAmount;
        }

        try
        {
            // Reuse the open intent when it can still be paid and has the right amount.
            if (!string.IsNullOrEmpty(payment.StripePaymentIntentId))
            {
                var existing = await gateway.GetIntentAsync(payment.StripePaymentIntentId, ct);

                if (existing is not null && PaymentRules.IsPayable(existing.Status)
                    && existing.AmountMinor == amountMinor && existing.ClientSecret is not null)
                {
                    if (changed)
                        await ctx.SaveChangesAsync(ct);

                    return ToDto(payment, existing.ClientSecret);
                }

                if (existing is { Status: "succeeded" or "processing" or "requires_capture" })
                    throw new MarketBusinessRuleException("payment.intent.inProgress", "A payment for this reservation is already being processed.");

                // Wrong amount or an intent that can no longer be paid: replace it.
                if (existing is not null && existing.Status != "canceled")
                    await gateway.CancelIntentAsync(existing.Id, ct);

                payment.IntentAttempt++;
                payment.StripePaymentIntentId = null;
            }

            var intent = await gateway.CreateIntentAsync(new CreateIntentRequest(
                amountMinor, payment.Currency, payment.Id, reservation.Id,
                PaymentRules.IntentKey(payment.Id, amountMinor, payment.IntentAttempt)), ct);

            payment.StripePaymentIntentId = intent.Id;
            await ctx.SaveChangesAsync(ct);

            return ToDto(payment, intent.ClientSecret
                ?? throw new MarketBusinessRuleException("payment.intent.failed", "The payment provider did not return a client secret."));
        }
        catch (PaymentGatewayException ex)
        {
            logger.LogError(ex, "Creating the payment intent for reservation {ReservationId} failed.", reservation.Id);
            throw new MarketBusinessRuleException("payment.intent.failed", "The payment could not be started. Please try again.", ex);
        }
    }

    private static CreatePaymentIntentCommandDto ToDto(ReservationPaymentEntity payment, string clientSecret) => new()
    {
        PaymentId = payment.Id,
        ClientSecret = clientSecret,
        Amount = payment.Amount,
        Currency = payment.Currency
    };
}
