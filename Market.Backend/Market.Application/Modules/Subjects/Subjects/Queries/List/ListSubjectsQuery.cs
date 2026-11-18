namespace Market.Application.Modules.Subjects.Subjects.Queries.List;

public sealed class ListSubjectsQuery : BasePagedQuery<ListSubjectsQueryDto>
{
    /// <summary>Case-insensitive "contains" filter on the name.</summary>
    public string? Name { get; init; }

    /// <summary>Exact match on the difficulty level.</summary>
    public string? DifficultyLevel { get; init; }

    /// <summary>Only subjects linked to this category.</summary>
    public int? CategoryId { get; init; }

    /// <summary>true = only subjects with a description, false = only without.</summary>
    public bool? HasDescription { get; init; }

    /// <summary>Only subjects taught by at least this many tutors.</summary>
    public int? MinTutors { get; init; }

    /// <summary>Name, DifficultyLevel or TutorCount.</summary>
    public string SortBy { get; init; } = SortByName;

    /// <summary>asc or desc.</summary>
    public string SortDir { get; init; } = "asc";

    public const string SortByName = "Name";
    public const string SortByDifficultyLevel = "DifficultyLevel";
    public const string SortByTutorCount = "TutorCount";
}
