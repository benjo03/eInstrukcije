using Market.Domain.Entities.Tutoring;

namespace Market.Application.Modules.Tutoring.Students.Queries.List;

/// <summary>
/// Admin list of students. Filters, sorting and paging all run in the database.
/// Replaces the old StudentSearchObject (SearchTerm, Grade, EducationLevel, CityId, PrefferedMode, IsUserIncluded, Page, PageSize).
/// </summary>
public sealed class ListStudentsQuery : BasePagedQuery<ListStudentsQueryDto>
{
    /// <summary>"Contains" filter on first name, last name, email or username.</summary>
    public string? Search { get; init; }

    public int? Grade { get; init; }

    public EducationLevel? EducationLevel { get; init; }

    public int? CityId { get; init; }

    public PreferredLessonMode? PreferredMode { get; init; }

    /// <summary>FirstName, LastName, Email, City, EducationLevel or Grade.</summary>
    public string SortBy { get; init; } = SortByLastName;

    /// <summary>asc or desc.</summary>
    public string SortDir { get; init; } = "asc";

    public const string SortByFirstName = "FirstName";
    public const string SortByLastName = "LastName";
    public const string SortByEmail = "Email";
    public const string SortByCity = "City";
    public const string SortByEducationLevel = "EducationLevel";
    public const string SortByGrade = "Grade";

    public static readonly string[] SortFields =
        [SortByFirstName, SortByLastName, SortByEmail, SortByCity, SortByEducationLevel, SortByGrade];
}
