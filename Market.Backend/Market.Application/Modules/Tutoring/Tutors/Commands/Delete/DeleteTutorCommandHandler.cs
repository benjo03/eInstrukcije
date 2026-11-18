namespace Market.Application.Modules.Tutoring.Tutors.Commands.Delete;

public sealed class DeleteTutorCommandHandler(IAppDbContext ctx, TimeProvider clock)
    : IRequestHandler<DeleteTutorCommand, Unit>
{
    public async Task<Unit> Handle(DeleteTutorCommand request, CancellationToken ct)
    {
        var tutor = await ctx.Tutors
            .Include(x => x.User)
            .Include(x => x.TutorSubjects)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct)
            ?? throw new MarketNotFoundException($"Tutor (ID={request.Id}) was not found.");

        // TODO (Lesson/Reservation steps): refuse or cancel when the tutor still has lessons or reservations.

        // Soft delete does not cascade, so the dependent rows are removed here.
        foreach (var link in tutor.TutorSubjects)
            ctx.TutorSubjects.Remove(link);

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
