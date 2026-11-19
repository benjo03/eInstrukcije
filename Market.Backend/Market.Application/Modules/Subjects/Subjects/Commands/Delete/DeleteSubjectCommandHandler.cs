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

        if (await context.TutorSubjects.AnyAsync(x => x.SubjectId == request.Id, cancellationToken))
            throw new MarketConflictException("The subject cannot be deleted because a tutor still teaches it.");

        // Lessons keep a reference to their subject, so a subject that was ever booked cannot be deleted.
        if (await context.Lessons.AnyAsync(x => x.SubjectId == request.Id, cancellationToken))
            throw new MarketConflictException("The subject cannot be deleted because lessons use it.");

        // Soft delete does not cascade, so the join rows are removed here.
        foreach (var link in subject.SubjectCategories)
            context.SubjectCategories.Remove(link);

        context.Subjects.Remove(subject);
        await context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
