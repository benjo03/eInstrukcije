namespace Market.Application.Modules.Subjects.Subjects.Commands.Delete;

public class DeleteSubjectCommand : IRequest<Unit>
{
    public required int Id { get; set; }
}
