using Market.Application.Modules.Identity.Users.Shared;

namespace Market.Application.Modules.Tutoring.Students.Commands.UpdateMyProfile;

public sealed class UpdateMyStudentProfileCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<UpdateMyStudentProfileCommand, Unit>
{
    public async Task<Unit> Handle(UpdateMyStudentProfileCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketForbiddenException("User is not authenticated.");

        var student = await ctx.Students
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.UserId == userId && x.User.IsEnabled, ct)
            ?? throw new MarketNotFoundException("Student profile was not found.");

        await UserAccountChecks.EnsureAccountIsUniqueAsync(ctx, request.Username, request.Email, userId, ct);
        await UserAccountChecks.EnsureCityExistsAsync(ctx, request.CityId, ct);

        // Every field is assigned from its own request field (professor item 9: no fallbacks).
        student.User.Firstname = request.FirstName.Trim();
        student.User.Lastname = request.LastName.Trim();
        student.User.Username = request.Username.Trim();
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
