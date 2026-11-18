namespace Market.Application.Modules.Tutoring.Tutors.Commands.Delete;

public sealed class DeleteTutorCommand : IRequest<Unit>
{
    public int Id { get; set; }
}
