using Market.Application.Modules.Chat.Messages.Shared;

namespace Market.Application.Abstractions;

/// <summary>
/// Pushes chat events to the browsers (SignalR in the API layer). Handlers save first and notify after; a failed push must
/// never fail the request, so implementations catch and log their own errors.
/// </summary>
public interface IChatNotifier
{
    /// <summary>Pushes a saved message to every connection of the sender (their other tabs) and of the receiver.</summary>
    Task MessageSentAsync(MessageDto message, CancellationToken ct);

    /// <summary>Tells both users that <paramref name="readerUserId"/> read the messages of <paramref name="otherUserId"/>.</summary>
    Task MessagesReadAsync(int readerUserId, int otherUserId, CancellationToken ct);
}
