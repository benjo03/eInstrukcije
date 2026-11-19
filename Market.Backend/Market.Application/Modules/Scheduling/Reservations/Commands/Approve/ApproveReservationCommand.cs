namespace Market.Application.Modules.Scheduling.Reservations.Commands.Approve;

/// <summary>The tutor of the reservation approves a Pending request. Id comes from the route; there is no tutor id (professor item 4).</summary>
public sealed class ApproveReservationCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }
}
