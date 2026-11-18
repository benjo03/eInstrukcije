namespace Market.Application.Modules.Subjects.Subjects.Queries.List;

public sealed class ListSubjectsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListSubjectsQuery, PageResult<ListSubjectsQueryDto>>
{
    public async Task<PageResult<ListSubjectsQueryDto>> Handle(ListSubjectsQuery request, CancellationToken ct)
    {
        // Everything below stays an IQueryable: filtering, sorting and paging run in the database.
        var q = ctx.Subjects.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Name))
        {
            var name = request.Name.Trim();
            q = q.Where(x => x.Name.Contains(name));
        }

        if (!string.IsNullOrWhiteSpace(request.DifficultyLevel))
        {
            var level = request.DifficultyLevel.Trim();
            q = q.Where(x => x.DifficultyLevel == level);
        }

        if (request.CategoryId is not null)
        {
            var categoryId = request.CategoryId.Value;
            q = q.Where(x => x.SubjectCategories.Any(sc => sc.CategoryId == categoryId));
        }

        if (request.HasDescription is true)
            q = q.Where(x => x.Description != null && x.Description != "");
        else if (request.HasDescription is false)
            q = q.Where(x => x.Description == null || x.Description == "");

        if (request.MinTutors is not null)
        {
            var minTutors = request.MinTutors.Value;
            q = q.Where(x => x.TutorSubjects.Select(ts => ts.TutorId).Distinct().Count() >= minTutors);
        }

        bool desc = request.SortDir == "desc";

        IOrderedQueryable<Domain.Entities.Subjects.SubjectEntity> ordered = request.SortBy switch
        {
            ListSubjectsQuery.SortByDifficultyLevel =>
                desc ? q.OrderByDescending(x => x.DifficultyLevel) : q.OrderBy(x => x.DifficultyLevel),
            ListSubjectsQuery.SortByTutorCount =>
                desc
                    ? q.OrderByDescending(x => x.TutorSubjects.Select(ts => ts.TutorId).Distinct().Count())
                    : q.OrderBy(x => x.TutorSubjects.Select(ts => ts.TutorId).Distinct().Count()),
            _ => desc ? q.OrderByDescending(x => x.Name) : q.OrderBy(x => x.Name)
        };

        var projectedQuery = ordered
            .ThenBy(x => x.Id)
            .Select(x => new ListSubjectsQueryDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                DifficultyLevel = x.DifficultyLevel,
                TutorCount = x.TutorSubjects.Select(ts => ts.TutorId).Distinct().Count(),
                Categories = x.SubjectCategories
                    .OrderBy(sc => sc.Category!.Name)
                    .Select(sc => new ListSubjectsCategoryDto
                    {
                        Id = sc.CategoryId,
                        Name = sc.Category!.Name
                    })
                    .ToList()
            });

        return await PageResult<ListSubjectsQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }
}
