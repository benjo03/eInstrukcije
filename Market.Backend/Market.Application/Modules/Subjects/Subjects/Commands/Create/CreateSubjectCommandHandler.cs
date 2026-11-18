using Market.Domain.Entities.Subjects;

namespace Market.Application.Modules.Subjects.Subjects.Commands.Create;

public class CreateSubjectCommandHandler(IAppDbContext context)
    : IRequestHandler<CreateSubjectCommand, int>
{
    public async Task<int> Handle(CreateSubjectCommand request, CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();
        var level = request.DifficultyLevel.Trim();

        bool exists = await context.Subjects
            .AnyAsync(x => x.Name == name && x.DifficultyLevel == level, cancellationToken);

        if (exists)
            throw new MarketConflictException("A subject with the same name and difficulty level already exists.");

        var categoryIds = request.CategoryIds.Distinct().ToList();

        int found = await context.Categories
            .CountAsync(x => categoryIds.Contains(x.Id), cancellationToken);

        if (found != categoryIds.Count)
            throw new MarketNotFoundException("One or more categories were not found.");

        var subject = new SubjectEntity
        {
            Name = name,
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            DifficultyLevel = level
        };

        context.Subjects.Add(subject);

        foreach (var categoryId in categoryIds)
        {
            context.SubjectCategories.Add(new SubjectCategoryEntity
            {
                Subject = subject,
                CategoryId = categoryId
            });
        }

        await context.SaveChangesAsync(cancellationToken);

        return subject.Id;
    }
}
