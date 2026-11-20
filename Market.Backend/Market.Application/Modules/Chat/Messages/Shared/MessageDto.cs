namespace Market.Application.Modules.Chat.Messages.Shared;

/// <summary>A chat message. The client tells which side it is by comparing <see cref="SenderUserId"/> with its own user id.</summary>
public sealed class MessageDto
{
    public int Id { get; init; }
    public int SenderUserId { get; init; }
    public int ReceiverUserId { get; init; }
    public string Content { get; init; } = string.Empty;

    /// <summary>Send time, UTC (<c>CreatedAtUtc</c>).</summary>
    public DateTime SentAtUtc { get; init; }

    public bool IsRead { get; init; }
}
