using Market.Application.Abstractions;
using Market.Application.Modules.Chat.Messages.Shared;
using Microsoft.AspNetCore.SignalR;

namespace Market.API.Hubs;

/// <summary>
/// <see cref="IChatNotifier"/> over SignalR. The message is already saved when this runs, so a failed push is only logged:
/// the receiver gets it from the history on the next load.
/// </summary>
public sealed class SignalRChatNotifier(IHubContext<ChatHub> hub, ILogger<SignalRChatNotifier> logger) : IChatNotifier
{
    public async Task MessageSentAsync(MessageDto message, CancellationToken ct)
    {
        try
        {
            // Sender too, so the sender's other tabs update.
            var users = new[] { message.SenderUserId.ToString(), message.ReceiverUserId.ToString() };
            await hub.Clients.Users(users).SendAsync(ChatHub.ReceiveMessage, message, ct);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Chat push failed for message {MessageId}.", message.Id);
        }
    }

    public async Task MessagesReadAsync(int readerUserId, int otherUserId, CancellationToken ct)
    {
        try
        {
            var users = new[] { readerUserId.ToString(), otherUserId.ToString() };
            await hub.Clients.Users(users).SendAsync(ChatHub.MessagesRead,
                new { ReaderUserId = readerUserId, OtherUserId = otherUserId }, ct);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Chat read push failed (reader {ReaderUserId}).", readerUserId);
        }
    }
}
