namespace Market.Application.Modules.Chat.Messages.Commands.MarkRead;

/// <summary>
/// Marks the messages the other user sent to the logged-in user as read. The other user id comes from the route;
/// the reader is always the logged-in user.
/// </summary>
public sealed class MarkMessagesReadCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int UserId { get; set; }
}
