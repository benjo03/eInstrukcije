using Microsoft.AspNetCore.SignalR;

namespace Market.API.Hubs;

/// <summary>
/// Push channel only, no business logic and no client-callable methods. Messages are sent through <c>POST Messages</c>
/// (validation, reservation rule and current user work like every other command); the server pushes <c>ReceiveMessage</c>
/// and <c>MessagesRead</c> from there. A connection belongs to the user id of the JWT (<c>ClaimTypes.NameIdentifier</c>,
/// the default user id provider).
/// </summary>
[Authorize]
public sealed class ChatHub : Hub
{
    public const string ReceiveMessage = "ReceiveMessage";
    public const string MessagesRead = "MessagesRead";
}
