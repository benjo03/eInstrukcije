using Market.Application.Modules.Payments.ReservationPayments.Commands.Create;
using Market.Application.Modules.Payments.ReservationPayments.Commands.Delete;
using Market.Application.Modules.Payments.ReservationPayments.Commands.Update;
using Market.Application.Modules.Payments.ReservationPayments.Queries.GetById;
using Market.Application.Modules.Payments.ReservationPayments.Queries.List;

namespace Market.API.Controllers;

/// <summary>Admin CRUD of reservation payments. The status is read-only here: only the Stripe webhook changes it (D24).</summary>
[ApiController]
[Route("[controller]")]
[Authorize(Policy = AuthPolicies.Admin)]
public class ReservationPaymentsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<PageResult<ReservationPaymentAdminDto>> List([FromQuery] ListReservationPaymentsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpGet("{id:int}")]
    public async Task<ReservationPaymentAdminDto> GetById(int id, CancellationToken ct)
    {
        return await sender.Send(new GetReservationPaymentByIdQuery { Id = id }, ct);
    }

    [HttpPost]
    public async Task<CreateReservationPaymentCommandDto> Create([FromBody] CreateReservationPaymentCommand command, CancellationToken ct)
    {
        return await sender.Send(command, ct);
    }

    [HttpPut("{id:int}")]
    public async Task Update(int id, [FromBody] UpdateReservationPaymentCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
    }

    [HttpDelete("{id:int}")]
    public async Task Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteReservationPaymentCommand { Id = id }, ct);
    }
}
