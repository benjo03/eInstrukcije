using Market.Domain.Entities.Chat;

namespace Market.Infrastructure.Database.Configurations.Chat;

public class MessageConfiguration : IEntityTypeConfiguration<MessageEntity>
{
    public void Configure(EntityTypeBuilder<MessageEntity> builder)
    {
        builder.ToTable("Messages");

        builder.Property(x => x.Content)
            .IsRequired()
            .HasMaxLength(MessageEntity.Constraints.ContentMaxLength);

        // datetime2 comes back with Kind Unspecified, so System.Text.Json would write the time without the "Z" and a browser
        // would read it as local time. The send time is always UTC, so the Kind is set on the way out (technical debt: the same
        // problem exists in the other modules).
        builder.Property(x => x.CreatedAtUtc)
            .HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

        builder
            .HasOne(x => x.SenderUser)
            .WithMany()
            .HasForeignKey(x => x.SenderUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.ReceiverUser)
            .WithMany()
            .HasForeignKey(x => x.ReceiverUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Conversation history (both directions) and the unread count / mark-as-read.
        builder.HasIndex(x => new { x.SenderUserId, x.ReceiverUserId });
        builder.HasIndex(x => new { x.ReceiverUserId, x.IsRead });
    }
}
