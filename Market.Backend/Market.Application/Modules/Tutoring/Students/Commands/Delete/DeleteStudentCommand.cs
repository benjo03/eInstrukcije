namespace Market.Application.Modules.Tutoring.Students.Commands.Delete;

public sealed class DeleteStudentCommand : IRequest<Unit>
{
    public int Id { get; set; }
}
