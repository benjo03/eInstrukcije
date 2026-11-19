using Market.Application.Modules.Payments.Shared;

namespace Market.Application.Modules.Payments.Payments.Queries.ListEarnings;

public sealed class ListMyEarningsQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<ListMyEarningsQuery, PageResult<PaymentListItemDto>>
{
    public async Task<PageResult<PaymentListItemDto>> Handle(ListMyEarningsQuery request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketForbiddenException("User is not authenticated.");

        if (!currentUser.IsTutor)
            throw new MarketForbiddenException("Only tutors have earnings.");

        var q = ctx.ReservationPayments.AsNoTracking()
            .Where(x => x.Reservation.Tutor.UserId == userId);

        q = PaymentListHelper.ApplyFilters(
            q, PaymentViewer.Tutor, request.Search, request.Status, null, null,
            request.DateFrom, request.DateTo, request.MinAmount, request.MaxAmount, null);

        var projected = PaymentListHelper.ProjectUser(PaymentListHelper.Sort(q, request.SortBy, request.SortDir));

        return await PageResult<PaymentListItemDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}
