namespace Market.Application.Modules.Tutoring.TutorSubjects.Commands.Remove;

public sealed class RemoveMyTutorSubjectCommand : IRequest<Unit>
{
    public int Id { get; set; }
}
