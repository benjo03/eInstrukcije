namespace Market.Application.Modules.Subjects.Subjects.Queries.GetById;

public class GetSubjectByIdQueryHandler(IAppDbContext context)
    : IRequestHandler<GetSubjectByIdQuery, GetSubjectByIdQueryDto>
{
    public async Task<GetSubjectByIdQueryDto> Handle(GetSubjectByIdQuery request, CancellationToken cancellationToken)
    {
        var subject = await context.Subjects
            .AsNoTracking()
            .Where(x => x.Id == request.Id)
            .Select(x => new GetSubjectByIdQueryDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                DifficultyLevel = x.DifficultyLevel,
                Categories = x.SubjectCategories
                    .OrderBy(sc => sc.Category!.Name)
                    .Select(sc => new GetSubjectByIdCategoryDto
                    {
                        Id = sc.CategoryId,
                        Name = sc.Category!.Name
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (subject is null)
            throw new MarketNotFoundException($"Subject with Id {request.Id} not found.");

        return subject;
    }
}
