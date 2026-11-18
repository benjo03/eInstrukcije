namespace Market.Application.Modules.Subjects.Subjects.Commands.Update;

public sealed class UpdateSubjectCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public required string DifficultyLevel { get; set; }
    public List<int> CategoryIds { get; set; } = new();
}
