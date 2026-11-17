namespace Market.Application.Modules.Auth.Queries.GetMe;

public sealed class GetMeQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<GetMeQuery, GetMeQueryDto>
{
    public async Task<GetMeQueryDto> Handle(GetMeQuery request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketForbiddenException("User is not authenticated.");

        return await ctx.Users
            .AsNoTracking()
            .Where(x => x.Id == userId && x.IsEnabled)
            .Select(x => new GetMeQueryDto
            {
                Id = x.Id,
                Username = x.Username,
                Email = x.Email,
                Firstname = x.Firstname,
                Lastname = x.Lastname,
                Age = x.Age,
                PhoneNumber = x.PhoneNumber,
                Gender = x.Gender,
                CityId = x.CityId,
                CityName = x.City != null ? x.City.Name : null,
                ProfileImageUrl = x.ProfileImageUrl,
                IsAdmin = x.IsAdmin,
                IsTutor = x.IsTutor,
                IsStudent = x.IsStudent
            })
            .FirstOrDefaultAsync(ct)
            ?? throw new MarketNotFoundException("User not found or disabled.");
    }
}
