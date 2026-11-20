using Market.Application.Modules.Chat.Messages.Shared;

namespace Market.Application.Modules.Chat.Messages.Commands.Send;

/// <summary>
/// Sends a message to another user. The sender is the logged-in user (from the token, never from the request).
/// Allowed only while a Pending, Approved or Paid reservation exists between the two.
/// </summary>
public sealed class SendMessageCommand : IRequest<MessageDto>
{
    public int ReceiverUserId { get; init; }
    public string Content { get; init; } = string.Empty;
}
