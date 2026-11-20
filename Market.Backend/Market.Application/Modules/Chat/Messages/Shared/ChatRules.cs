using Market.Domain.Entities.Chat;
using Market.Domain.Entities.Scheduling;

namespace Market.Application.Modules.Chat.Messages.Shared;

/// <summary>The chat rule and the helpers shared by the chat handlers. Everything stays an IQueryable.</summary>
public static class ChatRules
{
    /// <summary>
    /// Two users may send each other messages while a Pending, Approved or Paid reservation exists between them
    /// (a tutor and a student, either way round). Reading the history never needs it.
    /// </summary>
    public static IQueryable<ReservationEntity> OpenReservations(IQueryable<ReservationEntity> q) =>
        q.Where(r => r.Status == ReservationStatus.Pending
                     || r.Status == ReservationStatus.Approved
                     || r.Status == ReservationStatus.Paid);

    public static Task<bool> CanChatAsync(IAppDbContext ctx, int userId, int otherUserId, CancellationToken ct) =>
        OpenReservations(ctx.Reservations).AnyAsync(r =>
            (r.Tutor.UserId == userId && r.Student.UserId == otherUserId)
            || (r.Student.UserId == userId && r.Tutor.UserId == otherUserId), ct);

    /// <summary>
    /// Soft-deletes every message the user sent or received (used by the tutor and student delete handlers), so no message
    /// points to a hidden user. The caller saves.
    /// </summary>
    public static async Task RemoveAllAsync(IAppDbContext ctx, int userId, CancellationToken ct)
    {
        var messages = await ctx.Messages
            .Where(x => x.SenderUserId == userId || x.ReceiverUserId == userId)
            .ToListAsync(ct);

        foreach (var message in messages)
            ctx.Messages.Remove(message);
    }

    public static MessageDto ToDto(MessageEntity m) => new()
    {
        Id = m.Id,
        SenderUserId = m.SenderUserId,
        ReceiverUserId = m.ReceiverUserId,
        Content = m.Content,
        SentAtUtc = m.CreatedAtUtc,
        IsRead = m.IsRead
    };
}
