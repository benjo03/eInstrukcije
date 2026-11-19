namespace Market.Application.Modules.Payments.Payments.Queries.GetStatus;

public sealed class GetPaymentStatusQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<GetPaymentStatusQuery, GetPaymentStatusQueryDto>
{
    public async Task<GetPaymentStatusQueryDto> Handle(GetPaymentStatusQuery request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketForbiddenException("User is not authenticated.");

        // One query. The owner is decided on the row itself (professor items 4 and 18); a foreign student gets 403, never the data.
        var row = await ctx.Reservations
            .AsNoTracking()
            .Where(x => x.Id == request.ReservationId)
            .Select(x => new
            {
                Owner = x.Student.UserId == userId,
                ReservationStatus = x.Status,
                PaymentId = x.Payment == null ? (int?)null : x.Payment.Id,
                PaymentStatus = x.Payment == null ? (Market.Domain.Entities.Payments.ReservationPaymentStatus?)null : x.Payment.Status,
                Amount = x.Payment == null ? 0m : x.Payment.Amount,
                Currency = x.Payment == null ? "" : x.Payment.Currency,
                PaidAtUtc = x.Payment == null ? null : x.Payment.PaidAtUtc,
                FailureReason = x.Payment == null ? null : x.Payment.FailureReason
            })
            .FirstOrDefaultAsync(ct)
            ?? throw new MarketNotFoundException($"Reservation (ID={request.ReservationId}) was not found.");

        if (!row.Owner)
            throw new MarketForbiddenException("This reservation does not belong to you.");

        if (row.PaymentId is null || row.PaymentStatus is null)
            throw new MarketNotFoundException($"The payment of reservation (ID={request.ReservationId}) was not found.");

        return new GetPaymentStatusQueryDto
        {
            PaymentId = row.PaymentId.Value,
            ReservationId = request.ReservationId,
            ReservationStatus = row.ReservationStatus,
            PaymentStatus = row.PaymentStatus.Value,
            Amount = row.Amount,
            Currency = row.Currency,
            PaidAtUtc = row.PaidAtUtc,
            FailureReason = row.FailureReason
        };
    }
}
