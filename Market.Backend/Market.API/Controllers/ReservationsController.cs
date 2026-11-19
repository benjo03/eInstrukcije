using Market.Application.Modules.Scheduling.Reservations.Commands.Approve;
using Market.Application.Modules.Scheduling.Reservations.Commands.Reject;
using Market.Application.Modules.Scheduling.Reservations.Queries.ListMy;
using Market.Application.Modules.Scheduling.Reservations.Shared;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public class ReservationsController(ISender sender) : ControllerBase
{
    /// <summary>The logged-in tutor's or student's own reservations. The role comes from the token; the handler rejects admins.</summary>
    [HttpGet("me")]
    [Authorize]
    public async Task<PageResult<ReservationListItemDto>> ListMy([FromQuery] ListMyReservationsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    /// <summary>The tutor of the reservation approves a Pending request (ownership checked in the handler).</summary>
    [HttpPut("{id:int}/approve")]
    [Authorize(Policy = AuthPolicies.Tutor)]
    public async Task Approve(int id, CancellationToken ct)
    {
        await sender.Send(new ApproveReservationCommand { Id = id }, ct);
    }

    /// <summary>The tutor of the reservation rejects a Pending request; the lesson is cancelled and the slot is free.</summary>
    [HttpPut("{id:int}/reject")]
    [Authorize(Policy = AuthPolicies.Tutor)]
    public async Task Reject(int id, CancellationToken ct)
    {
        await sender.Send(new RejectReservationCommand { Id = id }, ct);
    }
}
