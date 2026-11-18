using Market.Domain.Entities.Subjects;

namespace Market.Application.Modules.Subjects.Subjects.Commands.Update;

public sealed class UpdateSubjectCommandHandler(IAppDbContext ctx)
    : IRequestHandler<UpdateSubjectCommand, Unit>
{
    public async Task<Unit> Handle(UpdateSubjectCommand request, CancellationToken ct)
    {
        var subject = await ctx.Subjects
            .Include(x => x.SubjectCategories)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (subject is null)
            throw new MarketNotFoundException($"Subject (ID={request.Id}) was not found.");

        var name = request.Name.Trim();
        var level = request.DifficultyLevel.Trim();

        bool duplicate = await ctx.Subjects
            .AnyAsync(x => x.Id != request.Id && x.Name == name && x.DifficultyLevel == level, ct);

        if (duplicate)
            throw new MarketConflictException("A subject with the same name and difficulty level already exists.");

        var categoryIds = request.CategoryIds.Distinct().ToList();

        int found = await ctx.Categories
            .CountAsync(x => categoryIds.Contains(x.Id), ct);

        if (found != categoryIds.Count)
            throw new MarketNotFoundException("One or more categories were not found.");

        // A category cannot be removed from the subject while a tutor still teaches it.
        var removedCategoryIds = subject.SubjectCategories
            .Where(x => !categoryIds.Contains(x.CategoryId))
            .Select(x => x.CategoryId)
            .ToList();

        if (removedCategoryIds.Count > 0
            && await ctx.TutorSubjects.AnyAsync(
                x => x.SubjectId == subject.Id
                     && x.CategoryId != null
                     && removedCategoryIds.Contains(x.CategoryId.Value), ct))
        {
            throw new MarketConflictException("A category cannot be removed because a tutor still teaches it in this subject.");
        }

        subject.Name = name;
        subject.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        subject.DifficultyLevel = level;

        // Sync the join rows: remove the ones no longer wanted, add the new ones.
        var existingIds = subject.SubjectCategories.Select(x => x.CategoryId).ToHashSet();

        foreach (var link in subject.SubjectCategories.Where(x => !categoryIds.Contains(x.CategoryId)))
            ctx.SubjectCategories.Remove(link);

        foreach (var categoryId in categoryIds.Where(id => !existingIds.Contains(id)))
        {
            ctx.SubjectCategories.Add(new SubjectCategoryEntity
            {
                SubjectId = subject.Id,
                CategoryId = categoryId
            });
        }

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
