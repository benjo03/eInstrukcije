using Market.Application.Modules.Payments.ReservationPayments.Queries.List;
using Market.Application.Modules.Payments.Shared;

namespace Market.Application.Modules.Payments.ReservationPayments.Queries.GetById;

public sealed class GetReservationPaymentByIdQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetReservationPaymentByIdQuery, ReservationPaymentAdminDto>
{
    public async Task<ReservationPaymentAdminDto> Handle(GetReservationPaymentByIdQuery request, CancellationToken ct)
    {
        return await PaymentListHelper
            .ProjectAdmin(ctx.ReservationPayments.AsNoTracking().Where(x => x.Id == request.Id))
            .FirstOrDefaultAsync(ct)
            ?? throw new MarketNotFoundException($"Reservation payment (ID={request.Id}) was not found.");
    }
}
