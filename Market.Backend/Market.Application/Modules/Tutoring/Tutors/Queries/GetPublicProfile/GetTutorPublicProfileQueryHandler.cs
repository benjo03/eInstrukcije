namespace Market.Application.Modules.Tutoring.Tutors.Queries.GetPublicProfile;

public sealed class GetTutorPublicProfileQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetTutorPublicProfileQuery, GetTutorPublicProfileQueryDto>
{
    public async Task<GetTutorPublicProfileQueryDto> Handle(GetTutorPublicProfileQuery request, CancellationToken ct)
    {
        return await ctx.Tutors
            .AsNoTracking()
            .Where(x => x.Id == request.Id && x.User.IsEnabled)
            .Select(x => new GetTutorPublicProfileQueryDto
            {
                Id = x.Id,
                FirstName = x.User.Firstname,
                LastName = x.User.Lastname,
                ProfileImageUrl = x.User.ProfileImageUrl,
                CityName = x.User.City != null ? x.User.City.Name : null,
                Qualifications = x.Qualifications,
                YearsOfExperience = x.YearsOfExperience,
                Availability = x.Availability,
                Policy = x.Policy,
                HourlyRate = x.HourlyRate,
                IsLiveAvailable = x.IsLiveAvailable,
                Rating = x.Rating,
                Subjects = x.TutorSubjects
                    .OrderBy(ts => ts.Subject.Name)
                    .ThenBy(ts => ts.Subject.DifficultyLevel)
                    .ThenBy(ts => ts.Category!.Name)
                    .Select(ts => new GetTutorPublicProfileSubjectDto
                    {
                        SubjectId = ts.SubjectId,
                        SubjectName = ts.Subject.Name,
                        DifficultyLevel = ts.Subject.DifficultyLevel,
                        CategoryId = ts.CategoryId,
                        CategoryName = ts.Category != null ? ts.Category.Name : null
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync(ct)
            ?? throw new MarketNotFoundException("Tutor was not found.");
    }
}
