using Market.Domain.Entities.Scheduling;

namespace Market.Application.Modules.Scheduling.Lessons.Commands.Create;

public sealed class CreateLessonCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<CreateLessonCommand, int>
{
    public async Task<int> Handle(CreateLessonCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketForbiddenException("User is not authenticated.");

        // The student is the caller. Only students book lessons.
        var studentId = await ctx.Students
            .Where(x => x.UserId == userId)
            .Select(x => (int?)x.Id)
            .FirstOrDefaultAsync(ct)
            ?? throw new MarketForbiddenException("Only students can book lessons.");

        var tutor = await ctx.Tutors
            .Where(x => x.Id == request.TutorId)
            .Select(x => new { x.Id, x.IsLiveAvailable })
            .FirstOrDefaultAsync(ct)
            ?? throw new MarketNotFoundException($"Tutor (ID={request.TutorId}) was not found.");

        // Same rule as the old project: the tutor must teach the subject (any category row counts, D5).
        var teaches = await ctx.TutorSubjects
            .AnyAsync(x => x.TutorId == tutor.Id && x.SubjectId == request.SubjectId, ct);

        if (!teaches)
            throw new MarketBusinessRuleException("lesson.subject.notTaught", "The tutor does not teach the selected subject.");

        if (request.Mode == LessonMode.InPerson && !tutor.IsLiveAvailable)
            throw new MarketBusinessRuleException("lesson.mode.notAvailable", "The tutor does not give in-person lessons.");

        // One query for both overlap checks. Only Scheduled lessons block a slot.
        var start = request.StartTime;
        var end = request.EndTime;

        var overlaps = await ctx.Lessons
            .AsNoTracking()
            .Where(x => x.Status == LessonStatus.Scheduled
                        && x.StartTime < end && start < x.EndTime
                        && (x.TutorId == tutor.Id || x.StudentId == studentId))
            .Select(x => new { x.TutorId, x.StudentId })
            .ToListAsync(ct);

        if (overlaps.Any(x => x.TutorId == tutor.Id))
            throw new MarketConflictException("The tutor already has a lesson at that time.");

        if (overlaps.Any(x => x.StudentId == studentId))
            throw new MarketConflictException("You already have a lesson at that time.");

        var lesson = new LessonEntity
        {
            StudentId = studentId,
            TutorId = tutor.Id,
            SubjectId = request.SubjectId,
            StartTime = start,
            EndTime = end,
            Status = LessonStatus.Scheduled,
            Mode = request.Mode
        };

        // D9: the booking is a request. The Pending reservation is saved together with the lesson (one SaveChanges),
        // and the Scheduled lesson keeps blocking the slot until the tutor decides.
        lesson.Reservation = new ReservationEntity
        {
            StudentId = studentId,
            TutorId = tutor.Id,
            Status = ReservationStatus.Pending
        };

        ctx.Lessons.Add(lesson);
        await ctx.SaveChangesAsync(ct);

        return lesson.Id;
    }
}
