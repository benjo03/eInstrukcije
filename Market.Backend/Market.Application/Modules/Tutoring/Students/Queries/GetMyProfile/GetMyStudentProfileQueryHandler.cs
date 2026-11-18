namespace Market.Application.Modules.Tutoring.Students.Queries.GetMyProfile;

public sealed class GetMyStudentProfileQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<GetMyStudentProfileQuery, GetMyStudentProfileQueryDto>
{
    public async Task<GetMyStudentProfileQueryDto> Handle(GetMyStudentProfileQuery request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketForbiddenException("User is not authenticated.");

        return await ctx.Students
            .AsNoTracking()
            .Where(x => x.UserId == userId && x.User.IsEnabled)
            .Select(x => new GetMyStudentProfileQueryDto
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
                Grade = x.Grade,
                EducationLevel = x.EducationLevel,
                PreferredMode = x.PreferredMode
            })
            .FirstOrDefaultAsync(ct)
            ?? throw new MarketNotFoundException("Student profile was not found.");
    }
}
