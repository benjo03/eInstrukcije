using Market.Application.Modules.Payments.Shared;

namespace Market.Application.Modules.Payments.ReservationPayments.Queries.List;

public sealed class ListReservationPaymentsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListReservationPaymentsQuery, PageResult<ReservationPaymentAdminDto>>
{
    public async Task<PageResult<ReservationPaymentAdminDto>> Handle(ListReservationPaymentsQuery request, CancellationToken ct)
    {
        var q = PaymentListHelper.ApplyFilters(
            ctx.ReservationPayments.AsNoTracking(), PaymentViewer.Admin,
            request.Search, request.Status, request.StudentId, request.TutorId,
            request.DateFrom, request.DateTo, request.MinAmount, request.MaxAmount, request.TutorExpensesPaid);

        var projected = PaymentListHelper.ProjectAdmin(PaymentListHelper.Sort(q, request.SortBy, request.SortDir));

        return await PageResult<ReservationPaymentAdminDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}
