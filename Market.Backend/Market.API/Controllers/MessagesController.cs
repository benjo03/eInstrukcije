using Market.Application.Modules.Chat.Messages.Commands.MarkRead;
using Market.Application.Modules.Chat.Messages.Commands.Send;
using Market.Application.Modules.Chat.Messages.Queries.GetConversation;
using Market.Application.Modules.Chat.Messages.Queries.GetUnreadCount;
using Market.Application.Modules.Chat.Messages.Queries.ListContacts;
using Market.Application.Modules.Chat.Messages.Queries.ListConversations;
using Market.Application.Modules.Chat.Messages.Shared;

namespace Market.API.Controllers;

/// <summary>
/// Chat over REST. The sender and the reader are always the logged-in user (from the token); the only user id in a route or body
/// is the other side. Live updates come from the SignalR hub at <c>/hubs/chat</c>.
/// </summary>
[ApiController]
[Route("[controller]")]
public class MessagesController(ISender sender) : ControllerBase
{
    /// <summary>My conversations: one row per other user with the last message and the unread count.</summary>
    [HttpGet("conversations")]
    [Authorize]
    public async Task<PageResult<ConversationDto>> ListConversations([FromQuery] ListConversationsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    /// <summary>The people I may message now (an open reservation between us).</summary>
    [HttpGet("contacts")]
    [Authorize]
    public async Task<PageResult<ContactDto>> ListContacts([FromQuery] ListContactsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    /// <summary>Unread messages sent to me (for the badge).</summary>
    [HttpGet("unread-count")]
    [Authorize]
    public async Task<UnreadCountDto> GetUnreadCount(CancellationToken ct)
    {
        return await sender.Send(new GetUnreadCountQuery(), ct);
    }

    /// <summary>The messages between me and one other user, newest first.</summary>
    [HttpGet("with/{userId:int}")]
    [Authorize]
    public async Task<PageResult<MessageDto>> GetConversation(
        int userId, [FromQuery] GetConversationQuery query, CancellationToken ct)
    {
        // The route id takes precedence over a query-string value.
        return await sender.Send(new GetConversationQuery
        {
            UserId = userId,
            Search = query.Search,
            SortDir = query.SortDir,
            Paging = query.Paging
        }, ct);
    }

    /// <summary>Send a message to another user (allowed while a Pending, Approved or Paid reservation exists between us).</summary>
    [HttpPost]
    [Authorize]
    public async Task<MessageDto> Send([FromBody] SendMessageCommand command, CancellationToken ct)
    {
        return await sender.Send(command, ct);
    }

    /// <summary>Mark the messages that user sent to me as read.</summary>
    [HttpPut("with/{userId:int}/read")]
    [Authorize]
    public async Task MarkRead(int userId, CancellationToken ct)
    {
        await sender.Send(new MarkMessagesReadCommand { UserId = userId }, ct);
    }
}
