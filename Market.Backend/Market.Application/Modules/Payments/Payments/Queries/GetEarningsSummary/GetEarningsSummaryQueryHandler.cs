using Market.Domain.Entities.Payments;

namespace Market.Application.Modules.Payments.Payments.Queries.GetEarningsSummary;

public sealed class GetEarningsSummaryQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<GetEarningsSummaryQuery, GetEarningsSummaryQueryDto>
{
    public async Task<GetEarningsSummaryQueryDto> Handle(GetEarningsSummaryQuery request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketForbiddenException("User is not authenticated.");

        if (!currentUser.IsTutor)
            throw new MarketForbiddenException("Only tutors have earnings.");

        var summary = await ctx.ReservationPayments
            .AsNoTracking()
            .Where(x => x.Reservation.Tutor.UserId == userId)
            .GroupBy(_ => 1)
            .Select(g => new GetEarningsSummaryQueryDto
            {
                EarnedAmount = g.Sum(x => x.Status == ReservationPaymentStatus.Succeeded ? x.TutorExpensesAmount : 0m),
                PaidOutAmount = g.Sum(x => x.Status == ReservationPaymentStatus.Succeeded && x.TutorExpensesPaid ? x.TutorExpensesAmount : 0m),
                PendingAmount = g.Sum(x => x.Status == ReservationPaymentStatus.Pending ? x.TutorExpensesAmount : 0m),
                RefundedAmount = g.Sum(x => x.RefundedAmount),
                SucceededCount = g.Count(x => x.Status == ReservationPaymentStatus.Succeeded),
                PendingCount = g.Count(x => x.Status == ReservationPaymentStatus.Pending)
            })
            .FirstOrDefaultAsync(ct);

        // No payments yet: all zeros (200, not 404).
        return summary ?? new GetEarningsSummaryQueryDto
        {
            EarnedAmount = 0, PaidOutAmount = 0, PendingAmount = 0, RefundedAmount = 0, SucceededCount = 0, PendingCount = 0
        };
    }
}
