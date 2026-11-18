namespace Market.Application.Modules.Tutoring.Tutors.Queries.Search;

/// <summary>Public tutor search. Filters, sorting and paging all run in the database.</summary>
public sealed class SearchTutorsQuery : BasePagedQuery<SearchTutorsQueryDto>
{
    /// <summary>"Contains" filter on first or last name.</summary>
    public string? Search { get; init; }

    public int? SubjectId { get; init; }

    /// <summary>
    /// The tutor teaches this category: an explicit row with that category, or a whole-subject row
    /// (no category) on a subject that is linked to it. With SubjectId set, the same row must match both.
    /// </summary>
    public int? CategoryId { get; init; }

    public decimal? MinPrice { get; init; }

    public decimal? MaxPrice { get; init; }

    public int? CityId { get; init; }

    /// <summary>true = only tutors who give lessons in person. false or null = no filter (as before).</summary>
    public bool? InPersonAvailable { get; init; }

    /// <summary>Rating, HourlyRate, YearsOfExperience or Name.</summary>
    public string SortBy { get; init; } = SortByRating;

    /// <summary>asc or desc. The default order is best rated first.</summary>
    public string SortDir { get; init; } = "desc";

    public const string SortByRating = "Rating";
    public const string SortByHourlyRate = "HourlyRate";
    public const string SortByYearsOfExperience = "YearsOfExperience";
    public const string SortByName = "Name";

    public static readonly string[] SortFields =
        [SortByRating, SortByHourlyRate, SortByYearsOfExperience, SortByName];
}
