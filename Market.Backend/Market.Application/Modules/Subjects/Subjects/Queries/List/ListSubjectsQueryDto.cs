namespace Market.Application.Modules.Subjects.Subjects.Queries.List;

public sealed class ListSubjectsQueryDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public string? Description { get; init; }
    public required string DifficultyLevel { get; init; }
    public required List<ListSubjectsCategoryDto> Categories { get; init; }

    /// <summary>Number of distinct tutors who teach this subject.</summary>
    public required int TutorCount { get; init; }
}

public sealed class ListSubjectsCategoryDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
}
