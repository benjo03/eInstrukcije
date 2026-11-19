namespace Market.Application.Modules.Scheduling.Reservations.Commands.Reject;

/// <summary>The tutor of the reservation rejects a Pending request; the lesson is cancelled and the slot is free. Id comes from the route.</summary>
public sealed class RejectReservationCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }
}
