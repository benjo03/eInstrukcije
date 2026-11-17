namespace Market.Application.Modules.Identity.Users.Queries.CheckUsername;

/// <summary>
/// Checks whether a username is free. If the caller is logged in, their own
/// account is ignored (the id is taken from the token, never from the client).
/// </summary>
public sealed class CheckUsernameQuery : IRequest<CheckUsernameQueryDto>
{
    public string Username { get; init; } = string.Empty;
}
