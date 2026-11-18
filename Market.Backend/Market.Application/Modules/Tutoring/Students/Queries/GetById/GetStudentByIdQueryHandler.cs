namespace Market.Application.Modules.Tutoring.Students.Queries.GetById;

public sealed class GetStudentByIdQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetStudentByIdQuery, GetStudentByIdQueryDto>
{
    public async Task<GetStudentByIdQueryDto> Handle(GetStudentByIdQuery request, CancellationToken ct)
    {
        return await ctx.Students
            .AsNoTracking()
            .Where(x => x.Id == request.Id)
            .Select(x => new GetStudentByIdQueryDto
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
            ?? throw new MarketNotFoundException($"Student (ID={request.Id}) was not found.");
    }
}
