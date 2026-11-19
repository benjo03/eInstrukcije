using Market.Application.Modules.Payments.Shared;

namespace Market.Application.Modules.Payments.Payments.Queries.ListMy;

public sealed class ListMyPaymentsQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<ListMyPaymentsQuery, PageResult<PaymentListItemDto>>
{
    public async Task<PageResult<PaymentListItemDto>> Handle(ListMyPaymentsQuery request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketForbiddenException("User is not authenticated.");

        if (!currentUser.IsStudent)
            throw new MarketForbiddenException("Only students have payments.");

        var q = ctx.ReservationPayments.AsNoTracking()
            .Where(x => x.Reservation.Student.UserId == userId);

        q = PaymentListHelper.ApplyFilters(
            q, PaymentViewer.Student, request.Search, request.Status, null, null,
            request.DateFrom, request.DateTo, request.MinAmount, request.MaxAmount, null);

        var projected = PaymentListHelper.ProjectUser(PaymentListHelper.Sort(q, request.SortBy, request.SortDir));

        return await PageResult<PaymentListItemDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}
