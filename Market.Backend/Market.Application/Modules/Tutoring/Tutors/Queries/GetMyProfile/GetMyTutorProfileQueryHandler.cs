namespace Market.Application.Modules.Tutoring.Tutors.Queries.GetMyProfile;

public sealed class GetMyTutorProfileQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<GetMyTutorProfileQuery, GetMyTutorProfileQueryDto>
{
    public async Task<GetMyTutorProfileQueryDto> Handle(GetMyTutorProfileQuery request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketForbiddenException("User is not authenticated.");

        return await ctx.Tutors
            .AsNoTracking()
            .Where(x => x.UserId == userId && x.User.IsEnabled)
            .Select(x => new GetMyTutorProfileQueryDto
            {
                Id = x.Id,
                Username = x.User.Username,
                Email = x.User.Email,
                FirstName = x.User.Firstname,
                LastName = x.User.Lastname,
                Gender = x.User.Gender,
                Age = x.User.Age,
                PhoneNumber = x.User.PhoneNumber,
                CityId = x.User.CityId,
                CityName = x.User.City != null ? x.User.City.Name : null,
                ProfileImageUrl = x.User.ProfileImageUrl,
                Qualifications = x.Qualifications,
                YearsOfExperience = x.YearsOfExperience,
                Availability = x.Availability,
                Policy = x.Policy,
                HourlyRate = x.HourlyRate,
                IsLiveAvailable = x.IsLiveAvailable,
                Rating = x.Rating
            })
            .FirstOrDefaultAsync(ct)
            ?? throw new MarketNotFoundException("Tutor profile was not found.");
    }
}
