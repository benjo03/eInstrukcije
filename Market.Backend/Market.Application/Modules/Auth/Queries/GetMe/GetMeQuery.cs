namespace Market.Application.Modules.Auth.Queries.GetMe;

/// <summary>
/// Returns the profile of the currently logged-in user (identity comes from the token only).
/// </summary>
public sealed class GetMeQuery : IRequest<GetMeQueryDto>
{
}
