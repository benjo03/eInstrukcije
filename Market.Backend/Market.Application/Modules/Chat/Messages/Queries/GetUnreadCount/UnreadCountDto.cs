namespace Market.Application.Modules.Chat.Messages.Queries.GetUnreadCount;

public sealed class UnreadCountDto
{
    /// <summary>All unread messages sent to me.</summary>
    public int Total { get; init; }

    /// <summary>Conversations (other users) with at least one unread message.</summary>
    public int Conversations { get; init; }
}
