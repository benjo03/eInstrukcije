namespace Market.Application.Modules.Lookups.Cities.Queries.List;

public sealed class ListCitiesQueryHandler(IAppDbContext ctx)
        : IRequestHandler<ListCitiesQuery, PageResult<ListCitiesQueryDto>>
{
    public async Task<PageResult<ListCitiesQueryDto>> Handle(
        ListCitiesQuery request, CancellationToken ct)
    {
        var q = ctx.Cities.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            q = q.Where(x => x.Name.Contains(request.Search)
                          || x.PostalCode.Contains(request.Search));
        }

        var projectedQuery = q.OrderBy(x => x.Name)
            .Select(x => new ListCitiesQueryDto
            {
                Id = x.Id,
                Name = x.Name,
                PostalCode = x.PostalCode
            });

        return await PageResult<ListCitiesQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }
}