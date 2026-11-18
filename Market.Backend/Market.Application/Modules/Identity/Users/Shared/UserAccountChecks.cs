namespace Market.Application.Modules.Identity.Users.Shared;

/// <summary>
/// Uniqueness and city checks shared by the tutor and student handlers.
/// Moved unchanged from Tutoring/Tutors/TutorAccountChecks (Student step, answer 4a).
/// </summary>
public static class UserAccountChecks
{
    /// <summary>
    /// One query. IgnoreQueryFilters because the unique indexes on Username and Email also cover soft-deleted users.
    /// <paramref name="username"/> null = do not check it (admin update).
    /// </summary>
    public static async Task EnsureAccountIsUniqueAsync(
        IAppDbContext ctx, string? username, string email, int? excludeUserId, CancellationToken ct)
    {
        var lowerEmail = email.Trim().ToLowerInvariant();
        var lowerUsername = username?.Trim().ToLowerInvariant();

        var clashes = await ctx.Users
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => (excludeUserId == null || x.Id != excludeUserId)
                        && (x.Email.ToLower() == lowerEmail
                            || (lowerUsername != null && x.Username.ToLower() == lowerUsername)))
            .Select(x => new
            {
                EmailTaken = x.Email.ToLower() == lowerEmail,
                UsernameTaken = lowerUsername != null && x.Username.ToLower() == lowerUsername
            })
            .ToListAsync(ct);

        if (clashes.Any(x => x.UsernameTaken))
            throw new MarketConflictException("Username is already taken.");

        if (clashes.Any(x => x.EmailTaken))
            throw new MarketConflictException("Email is already registered.");
    }

    public static async Task EnsureCityExistsAsync(IAppDbContext ctx, int cityId, CancellationToken ct)
    {
        if (!await ctx.Cities.AnyAsync(x => x.Id == cityId, ct))
            throw new MarketNotFoundException("City was not found.");
    }
}
