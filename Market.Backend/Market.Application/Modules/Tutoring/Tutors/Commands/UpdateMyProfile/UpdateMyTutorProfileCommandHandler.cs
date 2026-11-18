using Market.Application.Modules.Identity.Users.Shared;

namespace Market.Application.Modules.Tutoring.Tutors.Commands.UpdateMyProfile;

public sealed class UpdateMyTutorProfileCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<UpdateMyTutorProfileCommand, Unit>
{
    public async Task<Unit> Handle(UpdateMyTutorProfileCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketForbiddenException("User is not authenticated.");

        var tutor = await ctx.Tutors
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.UserId == userId && x.User.IsEnabled, ct)
            ?? throw new MarketNotFoundException("Tutor profile was not found.");

        await UserAccountChecks.EnsureAccountIsUniqueAsync(ctx, request.Username, request.Email, userId, ct);
        await UserAccountChecks.EnsureCityExistsAsync(ctx, request.CityId, ct);

        // Every field is assigned from its own request field (professor item 9: no fallbacks).
        tutor.User.Firstname = request.FirstName.Trim();
        tutor.User.Lastname = request.LastName.Trim();
        tutor.User.Username = request.Username.Trim();
        tutor.User.Email = request.Email.Trim();
        tutor.User.Gender = request.Gender.Trim();
        tutor.User.Age = request.Age;
        tutor.User.PhoneNumber = request.PhoneNumber.Trim();
        tutor.User.CityId = request.CityId;

        tutor.Qualifications = request.Qualifications.Trim();
        tutor.YearsOfExperience = request.YearsOfExperience;
        tutor.Availability = request.Availability.Trim();
        tutor.Policy = request.Policy.Trim();
        tutor.HourlyRate = request.HourlyRate;
        tutor.IsLiveAvailable = request.IsLiveAvailable;

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
