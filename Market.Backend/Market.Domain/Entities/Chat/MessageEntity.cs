using Market.Domain.Common;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Chat;

/// <summary>
/// One chat message from one user to another. The send time is <c>CreatedAtUtc</c> (UTC, D17).
/// Both sides point to <see cref="MarketUserEntity"/> (the user id, never the tutor or student id, professor item 16). No logic here.
/// </summary>
public class MessageEntity : BaseEntity
{
    public int SenderUserId { get; set; }
    public MarketUserEntity SenderUser { get; set; } = default!;

    public int ReceiverUserId { get; set; }
    public MarketUserEntity ReceiverUser { get; set; } = default!;

    public string Content { get; set; } = string.Empty;

    public bool IsRead { get; set; }

    public static class Constraints
    {
        public const int ContentMaxLength = 2000;
    }
}
