namespace Market.Application.Modules.Chat.Messages.Queries.ListConversations;

/// <summary>One row of the conversation list: the other user and the last message of the conversation.</summary>
public sealed class ConversationDto
{
    public int UserId { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string? ProfileImageUrl { get; init; }

    /// <summary>Admin, Tutor or Student.</summary>
    public string Role { get; init; } = string.Empty;

    public int LastMessageId { get; init; }
    public string LastMessage { get; init; } = string.Empty;
    public int LastMessageSenderUserId { get; init; }
    public DateTime LastMessageAtUtc { get; init; }

    /// <summary>Messages the other user sent to me that I have not read.</summary>
    public int UnreadCount { get; init; }
}
