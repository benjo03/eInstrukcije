namespace Market.Application.Modules.Identity.Users.Queries.CheckUsername;

public sealed class CheckUsernameQueryDto
{
    public required bool IsAvailable { get; init; }
}
