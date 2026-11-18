namespace Market.Application.Modules.Tutoring.Tutors.Queries.List;

/// <summary>Admin list of tutors. Filters, sorting and paging all run in the database.</summary>
public sealed class ListTutorsQuery : BasePagedQuery<ListTutorsQueryDto>
{
    /// <summary>"Contains" filter on the first name.</summary>
    public string? FirstName { get; init; }

    /// <summary>"Contains" filter on the last name.</summary>
    public string? LastName { get; init; }

    /// <summary>"Contains" filter on the email.</summary>
    public string? Email { get; init; }

    public int? CityId { get; init; }

    public decimal? MinHourlyRate { get; init; }

    public decimal? MaxHourlyRate { get; init; }

    public bool? IsLiveAvailable { get; init; }

    /// <summary>FirstName, LastName, City, HourlyRate, YearsOfExperience or Rating.</summary>
    public string SortBy { get; init; } = SortByLastName;

    /// <summary>asc or desc.</summary>
    public string SortDir { get; init; } = "asc";

    public const string SortByFirstName = "FirstName";
    public const string SortByLastName = "LastName";
    public const string SortByCity = "City";
    public const string SortByHourlyRate = "HourlyRate";
    public const string SortByYearsOfExperience = "YearsOfExperience";
    public const string SortByRating = "Rating";

    public static readonly string[] SortFields =
        [SortByFirstName, SortByLastName, SortByCity, SortByHourlyRate, SortByYearsOfExperience, SortByRating];
}
