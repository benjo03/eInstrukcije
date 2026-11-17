namespace Market.Application.Modules.Identity.Users.Queries.CheckUsername;

public sealed class CheckUsernameQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<CheckUsernameQuery, CheckUsernameQueryDto>
{
    public async Task<CheckUsernameQueryDto> Handle(CheckUsernameQuery request, CancellationToken ct)
    {
        var username = request.Username.Trim().ToLowerInvariant();
        var currentUserId = currentUser.UserId;

        // IgnoreQueryFilters: the unique index also covers soft-deleted users,
        // so their usernames are not available either.
        var taken = await ctx.Users
            .IgnoreQueryFilters()
            .AnyAsync(x => x.Username.ToLower() == username
                        && x.Id != currentUserId, ct);

        return new CheckUsernameQueryDto { IsAvailable = !taken };
    }
}
