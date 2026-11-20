using Market.Application.Modules.Chat.Messages.Shared;

namespace Market.Application.Modules.Chat.Messages.Queries.GetConversation;

/// <summary>
/// The messages between the logged-in user and one other user (the other user's id comes from the route; the first side is
/// always the token's user). Newest first, so page 1 is the latest messages; the client reverses the page for display.
/// An empty conversation is 200 with an empty page. History stays readable after the reservation ends.
/// </summary>
public sealed class GetConversationQuery : BasePagedQuery<MessageDto>
{
    public int UserId { get; init; }

    /// <summary>"Contains" filter on the message text.</summary>
    public string? Search { get; init; }

    /// <summary>desc = newest first (default), asc = oldest first.</summary>
    public string SortDir { get; init; } = "desc";
}
