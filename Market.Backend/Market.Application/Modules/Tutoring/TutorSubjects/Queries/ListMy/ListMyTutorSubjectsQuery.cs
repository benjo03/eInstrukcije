namespace Market.Application.Modules.Tutoring.TutorSubjects.Queries.ListMy;

/// <summary>Subjects of the logged-in tutor. The tutor comes from the token, there is no tutorId parameter.</summary>
public sealed class ListMyTutorSubjectsQuery : BasePagedQuery<ListMyTutorSubjectsQueryDto>
{
    /// <summary>"Contains" filter on the subject name.</summary>
    public string? Search { get; init; }

    public int? SubjectId { get; init; }

    public int? CategoryId { get; init; }

    /// <summary>SubjectName, DifficultyLevel or CategoryName.</summary>
    public string SortBy { get; init; } = SortBySubjectName;

    /// <summary>asc or desc.</summary>
    public string SortDir { get; init; } = "asc";

    public const string SortBySubjectName = "SubjectName";
    public const string SortByDifficultyLevel = "DifficultyLevel";
    public const string SortByCategoryName = "CategoryName";

    public static readonly string[] SortFields = [SortBySubjectName, SortByDifficultyLevel, SortByCategoryName];
}
