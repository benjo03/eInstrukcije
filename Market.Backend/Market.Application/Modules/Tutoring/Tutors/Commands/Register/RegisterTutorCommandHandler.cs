using Market.Application.Modules.Identity.Users.Shared;
using Market.Domain.Entities.Tutoring;

namespace Market.Application.Modules.Tutoring.Tutors.Commands.Register;

public sealed class RegisterTutorCommandHandler(IAppDbContext ctx, IPasswordHasher<MarketUserEntity> hasher)
    : IRequestHandler<RegisterTutorCommand, int>
{
    public async Task<int> Handle(RegisterTutorCommand request, CancellationToken ct)
    {
        await UserAccountChecks.EnsureAccountIsUniqueAsync(ctx, request.Username, request.Email, null, ct);
        await UserAccountChecks.EnsureCityExistsAsync(ctx, request.CityId, ct);

        // The role is fixed here, never taken from the request.
        var user = new MarketUserEntity
        {
            Firstname = request.FirstName.Trim(),
            Lastname = request.LastName.Trim(),
            Username = request.Username.Trim(),
            Email = request.Email.Trim(),
            Gender = request.Gender.Trim(),
            Age = request.Age,
            PhoneNumber = request.PhoneNumber.Trim(),
            CityId = request.CityId,
            IsTutor = true,
            IsEnabled = true
        };
        user.PasswordHash = hasher.HashPassword(user, request.Password);

        // One object graph, one SaveChangesAsync: the user and the profile are created in one transaction.
        var tutor = new TutorEntity
        {
            User = user,
            Qualifications = request.Qualifications.Trim(),
            YearsOfExperience = request.YearsOfExperience,
            Availability = request.Availability.Trim(),
            Policy = request.Policy.Trim(),
            HourlyRate = request.HourlyRate,
            IsLiveAvailable = request.IsLiveAvailable
        };

        ctx.Tutors.Add(tutor);
        await ctx.SaveChangesAsync(ct);

        return tutor.Id;
    }
}
