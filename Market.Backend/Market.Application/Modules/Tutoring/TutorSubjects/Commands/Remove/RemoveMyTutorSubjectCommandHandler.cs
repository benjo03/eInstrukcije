using Market.Application.Common.Time;
using Market.Application.Modules.Scheduling.Lessons.Shared;

namespace Market.Application.Modules.Tutoring.TutorSubjects.Commands.Remove;

public sealed class RemoveMyTutorSubjectCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser, SarajevoClock localClock)
    : IRequestHandler<RemoveMyTutorSubjectCommand, Unit>
{
    public async Task<Unit> Handle(RemoveMyTutorSubjectCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketForbiddenException("User is not authenticated.");

        var row = await ctx.TutorSubjects
            .Include(x => x.Tutor)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct)
            ?? throw new MarketNotFoundException("Tutor subject was not found.");

        // Ownership: the row must belong to the tutor of the logged-in user.
        if (row.Tutor.UserId != userId)
            throw new MarketForbiddenException("This subject does not belong to you.");

        // Lessons (Lesson step): the subject cannot be dropped while upcoming lessons use it and no other row keeps it.
        bool otherRowKeepsSubject = await ctx.TutorSubjects
            .AnyAsync(x => x.TutorId == row.TutorId && x.SubjectId == row.SubjectId && x.Id != row.Id, ct);

        if (!otherRowKeepsSubject
            && await LessonRules.Upcoming(ctx.Lessons, localClock).AnyAsync(x => x.TutorId == row.TutorId && x.SubjectId == row.SubjectId, ct))
            throw new MarketConflictException("You have upcoming lessons for this subject. Cancel them before removing it.");

        ctx.TutorSubjects.Remove(row);
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
