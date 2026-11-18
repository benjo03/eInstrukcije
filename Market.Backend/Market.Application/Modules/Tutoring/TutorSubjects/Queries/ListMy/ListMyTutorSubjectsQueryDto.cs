namespace Market.Application.Modules.Tutoring.TutorSubjects.Queries.ListMy;

public sealed class ListMyTutorSubjectsQueryDto
{
    public required int Id { get; init; }
    public required int SubjectId { get; init; }
    public required string SubjectName { get; init; }
    public required string DifficultyLevel { get; init; }
    public int? CategoryId { get; init; }
    public string? CategoryName { get; init; }
}
