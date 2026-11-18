using Market.Domain.Entities.Tutoring;

namespace Market.Application.Modules.Tutoring.TutorSubjects.Commands.Add;

public sealed class AddMyTutorSubjectCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<AddMyTutorSubjectCommand, Unit>
{
    public async Task<Unit> Handle(AddMyTutorSubjectCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketForbiddenException("User is not authenticated.");

        var tutorId = await ctx.Tutors
            .Where(x => x.UserId == userId && x.User.IsEnabled)
            .Select(x => (int?)x.Id)
            .FirstOrDefaultAsync(ct)
            ?? throw new MarketNotFoundException("Tutor profile was not found.");

        if (!await ctx.Subjects.AnyAsync(x => x.Id == request.SubjectId, ct))
            throw new MarketNotFoundException("Subject was not found.");

        var categoryIds = request.CategoryIds.Distinct().ToList();

        if (categoryIds.Count > 0)
        {
            // Every category must be linked to this subject.
            int linked = await ctx.SubjectCategories
                .CountAsync(x => x.SubjectId == request.SubjectId && categoryIds.Contains(x.CategoryId), ct);

            if (linked != categoryIds.Count)
                throw new MarketBusinessRuleException(
                    "category_not_in_subject", "One or more categories do not belong to this subject.");
        }

        // null = the whole subject.
        var wanted = categoryIds.Count == 0
            ? new List<int?> { null }
            : categoryIds.Select(id => (int?)id).ToList();

        var existing = await ctx.TutorSubjects
            .Where(x => x.TutorId == tutorId && x.SubjectId == request.SubjectId)
            .Select(x => x.CategoryId)
            .ToListAsync(ct);

        if (wanted.Any(existing.Contains))
            throw new MarketConflictException("The tutor already teaches this subject or category.");

        foreach (var categoryId in wanted)
        {
            ctx.TutorSubjects.Add(new TutorSubjectEntity
            {
                TutorId = tutorId,
                SubjectId = request.SubjectId,
                CategoryId = categoryId
            });
        }

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
