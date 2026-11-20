namespace Market.Application.Modules.Chat.Messages.Queries.ListConversations;

/// <summary>
/// The logged-in user's conversations, one row per other user, newest last message first (fixed order: it is a chat list,
/// not a table). The last message is found in the database with a group by, never by loading all messages.
/// </summary>
public sealed class ListConversationsQuery : BasePagedQuery<ConversationDto>
{
    /// <summary>"Contains" filter on the other user's name or on the last message text.</summary>
    public string? Search { get; init; }
}
