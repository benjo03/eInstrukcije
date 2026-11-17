namespace Market.Application.Modules.Lookups.Cities.Queries.List;

public sealed class ListCitiesQuery : BasePagedQuery<ListCitiesQueryDto>
{
    public string? Search { get; init; }
}