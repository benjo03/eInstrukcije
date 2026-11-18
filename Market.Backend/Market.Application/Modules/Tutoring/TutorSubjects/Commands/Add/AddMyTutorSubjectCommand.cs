namespace Market.Application.Modules.Tutoring.TutorSubjects.Commands.Add;

/// <summary>
/// Adds a subject to the logged-in tutor. The tutor comes from the token.
/// CategoryIds empty = the whole subject; otherwise one row per category.
/// </summary>
public sealed class AddMyTutorSubjectCommand : IRequest<Unit>
{
    public int SubjectId { get; set; }
    public List<int> CategoryIds { get; set; } = new();
}
