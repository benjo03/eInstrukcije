namespace Market.Application.Modules.Chat.Messages.Queries.ListContacts;

/// <summary>A user the logged-in user may start or continue a chat with (a reservation is open between them).</summary>
public sealed class ContactDto
{
    public int UserId { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string? ProfileImageUrl { get; init; }

    /// <summary>Tutor or Student.</summary>
    public string Role { get; init; } = string.Empty;
}
