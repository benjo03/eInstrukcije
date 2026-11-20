namespace Market.Application.Modules.Chat.Messages.Queries.GetUnreadCount;

/// <summary>The number of unread messages sent to the logged-in user (for the badge). No input.</summary>
public sealed class GetUnreadCountQuery : IRequest<UnreadCountDto>
{
}
