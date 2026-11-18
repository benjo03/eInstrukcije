namespace Market.Application.Modules.Tutoring.TutorSubjects.Commands.Remove;

public sealed class RemoveMyTutorSubjectCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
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

        ctx.TutorSubjects.Remove(row);
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
