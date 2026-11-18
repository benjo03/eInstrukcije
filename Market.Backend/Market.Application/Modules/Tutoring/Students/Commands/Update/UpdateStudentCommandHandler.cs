using Market.Application.Modules.Identity.Users.Shared;

namespace Market.Application.Modules.Tutoring.Students.Commands.Update;

public sealed class UpdateStudentCommandHandler(IAppDbContext ctx)
    : IRequestHandler<UpdateStudentCommand, Unit>
{
    public async Task<Unit> Handle(UpdateStudentCommand request, CancellationToken ct)
    {
        var student = await ctx.Students
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct)
            ?? throw new MarketNotFoundException($"Student (ID={request.Id}) was not found.");

        await UserAccountChecks.EnsureAccountIsUniqueAsync(ctx, null, request.Email, student.UserId, ct);
        await UserAccountChecks.EnsureCityExistsAsync(ctx, request.CityId, ct);

        // Every field is assigned from its own request field (professor item 9: no fallbacks).
        student.User.Firstname = request.FirstName.Trim();
        student.User.Lastname = request.LastName.Trim();
        student.User.Email = request.Email.Trim();
        student.User.Gender = request.Gender.Trim();
        student.User.Age = request.Age;
        student.User.PhoneNumber = request.PhoneNumber.Trim();
        student.User.CityId = request.CityId;

        student.Grade = request.Grade;
        student.EducationLevel = request.EducationLevel;
        student.PreferredMode = request.PreferredMode;

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
