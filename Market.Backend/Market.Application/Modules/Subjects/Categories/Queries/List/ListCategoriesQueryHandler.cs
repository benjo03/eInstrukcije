namespace Market.Application.Modules.Subjects.Categories.Queries.List;

public sealed class ListCategoriesQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListCategoriesQuery, PageResult<ListCategoriesQueryDto>>
{
    public async Task<PageResult<ListCategoriesQueryDto>> Handle(ListCategoriesQuery request, CancellationToken ct)
    {
        var q = ctx.Categories.AsNoTracking();

        if (request.SubjectId is not null)
        {
            var subjectId = request.SubjectId.Value;
            q = q.Where(x => x.SubjectCategories.Any(sc => sc.SubjectId == subjectId));
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            q = q.Where(x => x.Name.Contains(search));
        }

        var projectedQuery = q
            .OrderBy(x => x.Name)
            .Select(x => new ListCategoriesQueryDto
            {
                Id = x.Id,
                Name = x.Name
            });

        return await PageResult<ListCategoriesQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }
}
