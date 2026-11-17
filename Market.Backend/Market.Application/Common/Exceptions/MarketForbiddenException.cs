namespace Market.Application.Common.Exceptions;

/// <summary>
/// Thrown when the current user is authenticated but is not allowed to
/// access or change the requested resource (maps to HTTP 403).
/// </summary>
public sealed class MarketForbiddenException : Exception
{
    public MarketForbiddenException(string message) : base(message) { }
}
