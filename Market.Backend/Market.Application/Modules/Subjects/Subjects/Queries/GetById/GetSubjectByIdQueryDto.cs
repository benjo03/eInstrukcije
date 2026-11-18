namespace Market.Application.Modules.Subjects.Subjects.Queries.GetById;

public class GetSubjectByIdQueryDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public string? Description { get; init; }
    public required string DifficultyLevel { get; init; }
    public required List<GetSubjectByIdCategoryDto> Categories { get; init; }
}

public class GetSubjectByIdCategoryDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
}
