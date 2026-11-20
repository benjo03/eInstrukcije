using Market.Application.Common.Time;
using Market.Application.Modules.Payments.Shared;
using Market.Application.Modules.Scheduling.Lessons.Shared;

namespace Market.Application.Modules.Tutoring.Students.Commands.Delete;

public sealed class DeleteStudentCommandHandler(IAppDbContext ctx, TimeProvider clock, SarajevoClock localClock)
    : IRequestHandler<DeleteStudentCommand, Unit>
{
    public async Task<Unit> Handle(DeleteStudentCommand request, CancellationToken ct)
    {
        var student = await ctx.Students
            .Include(x => x.User)
            .Include(x => x.StudentSubjects)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct)
            ?? throw new MarketNotFoundException($"Student (ID={request.Id}) was not found.");

        // Lessons (Lesson step): refuse while the student has upcoming scheduled lessons (they must be cancelled first),
        // otherwise all remaining lessons are soft-deleted with the student, so no lesson points to a hidden student.
        var upcoming = await LessonRules.Upcoming(ctx.Lessons, localClock).CountAsync(x => x.StudentId == student.Id, ct);
        if (upcoming > 0)
            throw new MarketConflictException($"The student has {upcoming} upcoming lesson(s). Cancel them before deleting the student.");

        // Payments (Payment step, answer 6): refuse while one is paid and not refunded, or still has an open intent.
        var unsettled = await PaymentRules.CountUnsettledAsync(ctx, tutorId: null, studentId: student.Id, ct);
        if (unsettled > 0)
            throw new MarketConflictException($"The student has {unsettled} payment(s) that are paid and not refunded or still open. Settle them before deleting the student.");

        await LessonRules.RemoveAllAsync(ctx, tutorId: null, studentId: student.Id, ct);

        // Reservations: Pending and Approved ones always have an upcoming lesson (refused above); the rest are soft-deleted
        // with their lessons in RemoveAllAsync, which also soft-deletes their remaining payment rows.

        // Soft delete does not cascade, so the dependent rows are removed here (StudentSubjects are entity-only, D8).
        foreach (var link in student.StudentSubjects)
            ctx.StudentSubjects.Remove(link);

        // Chat messages the student sent or received are soft-deleted with the account (the other side loses that history).
        await Market.Application.Modules.Chat.Messages.Shared.ChatRules.RemoveAllAsync(ctx, student.UserId, ct);

        // The account can no longer log in or refresh.
        var now = clock.GetUtcNow().UtcDateTime;
        var tokens = await ctx.RefreshTokens
            .Where(x => x.UserId == student.UserId && !x.IsRevoked)
            .ToListAsync(ct);

        foreach (var token in tokens)
        {
            token.IsRevoked = true;
            token.RevokedAtUtc = now;
        }

        // The user is soft-deleted by setting the flag directly, NOT with ctx.Users.Remove(...):
        // marking the principal as Deleted while the student still points to it makes EF sever the
        // required Student.User association (InvalidOperationException, see the Tutor delete bug).
        student.User.IsEnabled = false;
        student.User.IsDeleted = true;

        // The student itself is a normal soft delete through the DbSet (SaveChanges turns it into IsDeleted = 1).
        ctx.Students.Remove(student);

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
