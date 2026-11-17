namespace Market.Application.Modules.Lookups.Cities.Queries.List;

public sealed class ListCitiesQueryDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required string PostalCode { get; init; }
}