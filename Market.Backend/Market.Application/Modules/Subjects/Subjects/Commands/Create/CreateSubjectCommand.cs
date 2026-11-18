namespace Market.Application.Modules.Subjects.Subjects.Commands.Create;

public class CreateSubjectCommand : IRequest<int>
{
    public required string Name { get; set; }
    public string? Description { get; set; }
    public required string DifficultyLevel { get; set; }
    public List<int> CategoryIds { get; set; } = new();
}
