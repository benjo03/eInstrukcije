using Market.Application.Modules.Identity.Users.Shared;

namespace Market.Application.Modules.Tutoring.Tutors.Commands.Update;

public sealed class UpdateTutorCommandHandler(IAppDbContext ctx)
    : IRequestHandler<UpdateTutorCommand, Unit>
{
    public async Task<Unit> Handle(UpdateTutorCommand request, CancellationToken ct)
    {
        var tutor = await ctx.Tutors
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct)
            ?? throw new MarketNotFoundException($"Tutor (ID={request.Id}) was not found.");

        await UserAccountChecks.EnsureAccountIsUniqueAsync(ctx, null, request.Email, tutor.UserId, ct);
        await UserAccountChecks.EnsureCityExistsAsync(ctx, request.CityId, ct);

        // Every field is assigned from its own request field (professor item 9: no fallbacks).
        tutor.User.Firstname = request.FirstName.Trim();
        tutor.User.Lastname = request.LastName.Trim();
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
