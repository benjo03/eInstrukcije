namespace Market.Application.Modules.Subjects.Subjects.Commands.Delete;

public class DeleteSubjectCommandHandler(IAppDbContext context)
    : IRequestHandler<DeleteSubjectCommand, Unit>
{
    public async Task<Unit> Handle(DeleteSubjectCommand request, CancellationToken cancellationToken)
    {
        var subject = await context.Subjects
            .Include(x => x.SubjectCategories)
            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (subject is null)
            throw new MarketNotFoundException("Subject not found.");

        // TODO (Tutor step): throw MarketConflictException if a tutor still uses this subject.

        // Soft delete does not cascade, so the join rows are removed here.
        foreach (var link in subject.SubjectCategories)
            context.SubjectCategories.Remove(link);

        context.Subjects.Remove(subject);
        await context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
