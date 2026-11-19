using Market.Domain.Entities.Payments;

namespace Market.Infrastructure.Database.Configurations.Payments;

public class ReservationPaymentConfiguration : IEntityTypeConfiguration<ReservationPaymentEntity>
{
    public void Configure(EntityTypeBuilder<ReservationPaymentEntity> builder)
    {
        builder.ToTable("ReservationPayments", t =>
        {
            t.HasCheckConstraint("CK_ReservationPayments_Amount", "[Amount] > 0");
            t.HasCheckConstraint("CK_ReservationPayments_RefundedAmount", "[RefundedAmount] >= 0 AND [RefundedAmount] <= [Amount]");
        });

        // Status is stored as int (EF default): Pending 0, Succeeded 1, Failed 2, Refunded 3, Cancelled 4.
        // Decimals use the context convention (precision 18, scale 2).

        builder.Property(x => x.Currency)
            .IsRequired()
            .HasMaxLength(ReservationPaymentEntity.Constraints.CurrencyLength);

        builder.Property(x => x.StripePaymentIntentId).HasMaxLength(ReservationPaymentEntity.Constraints.StripeIdMaxLength);
        builder.Property(x => x.StripeRefundId).HasMaxLength(ReservationPaymentEntity.Constraints.StripeIdMaxLength);
        builder.Property(x => x.FailureReason).HasMaxLength(ReservationPaymentEntity.Constraints.FailureReasonMaxLength);
        builder.Property(x => x.AdminNote).HasMaxLength(ReservationPaymentEntity.Constraints.AdminNoteMaxLength);

        builder
            .HasOne(x => x.Reservation)
            .WithOne(x => x.Payment)
            .HasForeignKey<ReservationPaymentEntity>(x => x.ReservationId)
            .OnDelete(DeleteBehavior.Restrict);

        // One live payment per reservation (professor item 11), also enforced by the database. A retry reuses the row.
        builder
            .HasIndex(x => x.ReservationId)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder
            .HasIndex(x => x.StripePaymentIntentId)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0 AND [StripePaymentIntentId] IS NOT NULL");

        builder.HasIndex(x => x.Status);
    }
}
