using Market.Application.Common.Time;
using Market.Application.Modules.Payments.Shared;
using Market.Application.Modules.Scheduling.Lessons.Shared;

namespace Market.Application.Modules.Tutoring.Tutors.Commands.Delete;

public sealed class DeleteTutorCommandHandler(IAppDbContext ctx, TimeProvider clock, SarajevoClock localClock)
    : IRequestHandler<DeleteTutorCommand, Unit>
{
    public async Task<Unit> Handle(DeleteTutorCommand request, CancellationToken ct)
    {
        var tutor = await ctx.Tutors
            .Include(x => x.User)
            .Include(x => x.TutorSubjects)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct)
            ?? throw new MarketNotFoundException($"Tutor (ID={request.Id}) was not found.");

        // Lessons (Lesson step): refuse while the tutor has upcoming scheduled lessons (they must be cancelled first),
        // otherwise all remaining lessons are soft-deleted with the tutor, so no lesson points to a hidden tutor.
        var upcoming = await LessonRules.Upcoming(ctx.Lessons, localClock).CountAsync(x => x.TutorId == tutor.Id, ct);
        if (upcoming > 0)
            throw new MarketConflictException($"The tutor has {upcoming} upcoming lesson(s). Cancel them before deleting the tutor.");

        // Payments (Payment step, answer 6): refuse while one is paid and not refunded, or still has an open intent.
        var unsettled = await PaymentRules.CountUnsettledAsync(ctx, tutorId: tutor.Id, studentId: null, ct);
        if (unsettled > 0)
            throw new MarketConflictException($"The tutor has {unsettled} payment(s) that are paid and not refunded or still open. Settle them before deleting the tutor.");

        await LessonRules.RemoveAllAsync(ctx, tutorId: tutor.Id, studentId: null, ct);

        // Reservations: Pending and Approved ones always have an upcoming lesson (refused above); the rest are soft-deleted
        // with their lessons in RemoveAllAsync, which also soft-deletes their remaining payment rows.

        // Soft delete does not cascade, so the dependent rows are removed here.
        foreach (var link in tutor.TutorSubjects)
            ctx.TutorSubjects.Remove(link);

        // Chat messages the tutor sent or received are soft-deleted with the account (the other side loses that history).
        await Market.Application.Modules.Chat.Messages.Shared.ChatRules.RemoveAllAsync(ctx, tutor.UserId, ct);

        // The account can no longer log in or refresh.
        var now = clock.GetUtcNow().UtcDateTime;
        var tokens = await ctx.RefreshTokens
            .Where(x => x.UserId == tutor.UserId && !x.IsRevoked)
            .ToListAsync(ct);

        foreach (var token in tokens)
        {
            token.IsRevoked = true;
            token.RevokedAtUtc = now;
        }

        // The user is soft-deleted by setting the flag directly, NOT with ctx.Users.Remove(...):
        // marking the principal as Deleted while the tutor still points to it makes EF sever the
        // required Tutor.User association (InvalidOperationException). The flag is the same thing
        // the soft-delete step in SaveChanges sets for a removed entity.
        tutor.User.IsEnabled = false;
        tutor.User.IsDeleted = true;

        // The tutor itself is a normal soft delete through the DbSet (SaveChanges turns it into IsDeleted = 1).
        ctx.Tutors.Remove(tutor);

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
